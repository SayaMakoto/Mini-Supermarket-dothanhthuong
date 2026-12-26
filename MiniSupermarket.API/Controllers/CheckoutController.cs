using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using MiniSupermarket.API.Models;
using System.Data;
using System.Security.Claims;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin,Cashier")]
    public class CheckoutController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public CheckoutController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // POST: api/checkout
        // ADO.NET + SqlTransaction: tạo hóa đơn, ghi chi tiết, trừ kho, tích điểm.
        [HttpPost]
        public IActionResult ProcessCheckout([FromBody] CheckoutRequestDto request)
        {
            if (request.Items == null || request.Items.Count == 0)
                return BadRequest(new { message = "Giỏ hàng rỗng, không thể tiến hành thanh toán!" });

            if (request.Items.Any(item => item.ProductId <= 0 || item.Quantity <= 0))
                return BadRequest(new { message = "Mã sản phẩm và số lượng phải lớn hơn 0." });

            string? cashierUsername = User.FindFirstValue(ClaimTypes.Name);
            if (string.IsNullOrWhiteSpace(cashierUsername))
                return Unauthorized();

            string connectionString = _configuration.GetConnectionString("DefaultConnection")!;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        int userId;
                        const string userSql = @"SELECT UserId
                                                 FROM Users
                                                 WHERE Username = @Username
                                                   AND IsActive = 1
                                                   AND Role IN ('Admin', 'Cashier')";
                        using (SqlCommand command = new SqlCommand(userSql, connection, transaction))
                        {
                            command.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = cashierUsername;
                            object? result = command.ExecuteScalar();
                            if (result == null || result == DBNull.Value)
                                throw new InvalidOperationException("Không tìm thấy tài khoản thu ngân đang hoạt động.");
                            userId = Convert.ToInt32(result);
                        }

                        if (request.CustomerId.HasValue)
                        {
                            const string customerSql = "SELECT COUNT(*) FROM Customers WHERE CustomerId = @CustomerId";
                            using SqlCommand command = new SqlCommand(customerSql, connection, transaction);
                            command.Parameters.Add("@CustomerId", SqlDbType.Int).Value = request.CustomerId.Value;
                            if (Convert.ToInt32(command.ExecuteScalar()) == 0)
                                throw new InvalidOperationException("Không tìm thấy khách hàng được chọn.");
                        }

                        // Gộp các dòng trùng ProductId để tổng tiền và kiểm tra tồn kho nhất quán.
                        var requestedItems = request.Items
                            .GroupBy(item => item.ProductId)
                            .Select(group => new { ProductId = group.Key, Quantity = group.Sum(item => item.Quantity) })
                            .ToList();

                        decimal finalAmount = 0m;
                        foreach (var item in requestedItems)
                        {
                            const string productSql = "SELECT Price FROM Products WHERE ProductId = @ProductId";
                            using SqlCommand command = new SqlCommand(productSql, connection, transaction);
                            command.Parameters.Add("@ProductId", SqlDbType.Int).Value = item.ProductId;
                            object? result = command.ExecuteScalar();
                            if (result == null || result == DBNull.Value)
                                throw new InvalidOperationException($"Không tìm thấy sản phẩm ID={item.ProductId}.");
                            finalAmount += Convert.ToDecimal(result) * item.Quantity;
                        }

                        int rewardPoints = request.CustomerId.HasValue
                            ? (int)(finalAmount / 10_000m)
                            : 0;
                        int totalItems = requestedItems.Sum(item => item.Quantity);

                        const string insertOrderSql = @"INSERT INTO Orders
                                (OrderDate, TotalAmount, UserId, CustomerId, RewardPointsAwarded)
                            OUTPUT INSERTED.OrderId
                            VALUES (@OrderDate, @TotalAmount, @UserId, @CustomerId, @RewardPointsAwarded)";

                        int orderId;
                        using (SqlCommand command = new SqlCommand(insertOrderSql, connection, transaction))
                        {
                            command.Parameters.Add("@OrderDate", SqlDbType.DateTime2).Value = DateTime.UtcNow;
                            command.Parameters.Add("@TotalAmount", SqlDbType.Decimal).Value = finalAmount;
                            command.Parameters["@TotalAmount"].Precision = 18;
                            command.Parameters["@TotalAmount"].Scale = 2;
                            command.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                            command.Parameters.Add("@CustomerId", SqlDbType.Int).Value =
                                request.CustomerId.HasValue ? request.CustomerId.Value : DBNull.Value;
                            command.Parameters.Add("@RewardPointsAwarded", SqlDbType.Int).Value = rewardPoints;
                            orderId = Convert.ToInt32(command.ExecuteScalar());
                        }

                        foreach (var item in requestedItems)
                        {
                            // Conditional update detects stock shortage and protects against concurrent checkout.
                            const string updateStockSql = @"UPDATE Products
                                SET StockQuantity = StockQuantity - @Quantity
                                WHERE ProductId = @ProductId AND StockQuantity >= @Quantity";
                            using (SqlCommand command = new SqlCommand(updateStockSql, connection, transaction))
                            {
                                command.Parameters.Add("@Quantity", SqlDbType.Int).Value = item.Quantity;
                                command.Parameters.Add("@ProductId", SqlDbType.Int).Value = item.ProductId;
                                if (command.ExecuteNonQuery() == 0)
                                {
                                    const string getStockSql = @"SELECT ProductName, StockQuantity
                                        FROM Products WHERE ProductId = @ProductId";
                                    using SqlCommand stockCommand = new SqlCommand(getStockSql, connection, transaction);
                                    stockCommand.Parameters.Add("@ProductId", SqlDbType.Int).Value = item.ProductId;
                                    using SqlDataReader reader = stockCommand.ExecuteReader();
                                    if (!reader.Read())
                                        throw new InvalidOperationException($"Không tìm thấy sản phẩm ID={item.ProductId}.");

                                    string productName = reader["ProductName"].ToString() ?? string.Empty;
                                    int currentStock = Convert.ToInt32(reader["StockQuantity"]);
                                    throw new InvalidOperationException(
                                        $"Sản phẩm '{productName}' (ID: {item.ProductId}) không đủ tồn kho! " +
                                        $"(Tồn kho thực tế: {currentStock}, Số lượng yêu cầu mua: {item.Quantity})");
                                }
                            }

                            const string insertDetailSql = @"INSERT INTO OrderDetails
                                    (OrderId, ProductId, Quantity, UnitPrice)
                                SELECT @OrderId, ProductId, @Quantity, Price
                                FROM Products WHERE ProductId = @ProductId";
                            using (SqlCommand command = new SqlCommand(insertDetailSql, connection, transaction))
                            {
                                command.Parameters.Add("@OrderId", SqlDbType.Int).Value = orderId;
                                command.Parameters.Add("@ProductId", SqlDbType.Int).Value = item.ProductId;
                                command.Parameters.Add("@Quantity", SqlDbType.Int).Value = item.Quantity;
                                command.ExecuteNonQuery();
                            }
                        }

                        if (request.CustomerId.HasValue && rewardPoints > 0)
                        {
                            const string updatePointsSql = @"UPDATE Customers
                                SET RewardPoints = RewardPoints + @Points
                                WHERE CustomerId = @CustomerId";
                            using SqlCommand command = new SqlCommand(updatePointsSql, connection, transaction);
                            command.Parameters.Add("@Points", SqlDbType.Int).Value = rewardPoints;
                            command.Parameters.Add("@CustomerId", SqlDbType.Int).Value = request.CustomerId.Value;
                            command.ExecuteNonQuery();
                        }

                        transaction.Commit();
                        return Ok(new
                        {
                            success = true,
                            message = "Thanh toán hóa đơn POS thành công!",
                            orderId,
                            totalItems,
                            finalAmount,
                            rewardPointsAdded = rewardPoints
                        });
                    }
                    catch (Exception ex)
                    {
                        try
                        {
                            transaction.Rollback();
                        }
                        catch (Exception rollbackEx)
                        {
                            return StatusCode(500, new
                            {
                                success = false,
                                message = "Lỗi khi Rollback transaction: " + rollbackEx.Message
                            });
                        }

                        return BadRequest(new
                        {
                            success = false,
                            message = "Giao dịch thanh toán bị hủy và đã được Rollback an toàn!",
                            errorDetail = ex.Message
                        });
                    }
                }
            }
        }

        // DELETE: api/checkout/cancel/{orderId}
        // Hoàn tồn kho, trừ lại điểm đã phát và xóa hóa đơn trong cùng transaction.
        [HttpDelete("cancel/{orderId:int}")]
        public IActionResult CancelOrder(int orderId)
        {
            string? currentUsername = User.FindFirstValue(ClaimTypes.Name);
            if (string.IsNullOrWhiteSpace(currentUsername))
                return Unauthorized();

            string connectionString = _configuration.GetConnectionString("DefaultConnection")!;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        int? customerId;
                        int pointsToDeduct;
                        int orderUserId;

                        const string getOrderSql = @"SELECT CustomerId, RewardPointsAwarded, UserId
                                                     FROM Orders
                                                     WHERE OrderId = @OrderId";
                        using (SqlCommand command = new SqlCommand(getOrderSql, connection, transaction))
                        {
                            command.Parameters.Add("@OrderId", SqlDbType.Int).Value = orderId;
                            using (SqlDataReader reader = command.ExecuteReader())
                            {
                                if (!reader.Read())
                                    throw new InvalidOperationException($"Không tìm thấy hóa đơn ID={orderId}.");

                                customerId = reader["CustomerId"] == DBNull.Value
                                    ? null
                                    : Convert.ToInt32(reader["CustomerId"]);
                                pointsToDeduct = Convert.ToInt32(reader["RewardPointsAwarded"]);
                                orderUserId = Convert.ToInt32(reader["UserId"]);
                            }
                        }

                        // Thu ngân chỉ được hủy hóa đơn do chính mình lập; Admin được hủy mọi hóa đơn.
                        if (!User.IsInRole("Admin"))
                        {
                            const string getCurrentUserIdSql = "SELECT UserId FROM Users WHERE Username = @Username";
                            using SqlCommand command = new SqlCommand(getCurrentUserIdSql, connection, transaction);
                            command.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = currentUsername;
                            object? userIdResult = command.ExecuteScalar();
                            if (userIdResult == null || userIdResult == DBNull.Value ||
                                Convert.ToInt32(userIdResult) != orderUserId)
                                throw new UnauthorizedAccessException("Bạn chỉ được hủy hóa đơn do mình lập.");
                        }

                        var itemsToRestore = new List<(int ProductId, int Quantity)>();
                        const string getDetailsSql = @"SELECT ProductId, Quantity
                                                       FROM OrderDetails
                                                       WHERE OrderId = @OrderId";
                        using (SqlCommand command = new SqlCommand(getDetailsSql, connection, transaction))
                        {
                            command.Parameters.Add("@OrderId", SqlDbType.Int).Value = orderId;
                            using (SqlDataReader reader = command.ExecuteReader())
                            {
                                while (reader.Read())
                                {
                                    itemsToRestore.Add((
                                        Convert.ToInt32(reader["ProductId"]),
                                        Convert.ToInt32(reader["Quantity"])));
                                }
                            }
                        }

                        foreach (var item in itemsToRestore)
                        {
                            const string restoreStockSql = @"UPDATE Products
                                SET StockQuantity = StockQuantity + @Quantity
                                WHERE ProductId = @ProductId";
                            using SqlCommand command = new SqlCommand(restoreStockSql, connection, transaction);
                            command.Parameters.Add("@Quantity", SqlDbType.Int).Value = item.Quantity;
                            command.Parameters.Add("@ProductId", SqlDbType.Int).Value = item.ProductId;
                            if (command.ExecuteNonQuery() == 0)
                                throw new InvalidOperationException($"Không tìm thấy sản phẩm ID={item.ProductId} để hoàn kho.");
                        }

                        if (customerId.HasValue && pointsToDeduct > 0)
                        {
                            const string deductPointsSql = @"UPDATE Customers
                                SET RewardPoints = CASE
                                    WHEN RewardPoints >= @Points THEN RewardPoints - @Points
                                    ELSE 0
                                END
                                WHERE CustomerId = @CustomerId";
                            using SqlCommand command = new SqlCommand(deductPointsSql, connection, transaction);
                            command.Parameters.Add("@Points", SqlDbType.Int).Value = pointsToDeduct;
                            command.Parameters.Add("@CustomerId", SqlDbType.Int).Value = customerId.Value;
                            if (command.ExecuteNonQuery() == 0)
                                throw new InvalidOperationException($"Không tìm thấy khách hàng ID={customerId.Value}.");
                        }

                        const string deleteDetailsSql = "DELETE FROM OrderDetails WHERE OrderId = @OrderId";
                        using (SqlCommand command = new SqlCommand(deleteDetailsSql, connection, transaction))
                        {
                            command.Parameters.Add("@OrderId", SqlDbType.Int).Value = orderId;
                            command.ExecuteNonQuery();
                        }

                        const string deleteOrderSql = "DELETE FROM Orders WHERE OrderId = @OrderId";
                        using (SqlCommand command = new SqlCommand(deleteOrderSql, connection, transaction))
                        {
                            command.Parameters.Add("@OrderId", SqlDbType.Int).Value = orderId;
                            if (command.ExecuteNonQuery() == 0)
                                throw new InvalidOperationException($"Không xóa được hóa đơn ID={orderId}.");
                        }

                        transaction.Commit();
                        return Ok(new
                        {
                            success = true,
                            message = $"Đã hủy hóa đơn #{orderId}, hoàn tồn kho và điều chỉnh điểm thưởng."
                        });
                    }
                    catch (Exception ex)
                    {
                        try
                        {
                            transaction.Rollback();
                        }
                        catch (Exception rollbackEx)
                        {
                            return StatusCode(500, new
                            {
                                success = false,
                                message = "Lỗi khi Rollback transaction: " + rollbackEx.Message
                            });
                        }

                        if (ex is UnauthorizedAccessException)
                            return Forbid();

                        if (ex is InvalidOperationException && ex.Message.StartsWith("Không tìm thấy hóa đơn"))
                            return NotFound(new { success = false, message = ex.Message });

                        return BadRequest(new
                        {
                            success = false,
                            message = "Hủy hóa đơn thất bại; transaction đã được Rollback.",
                            errorDetail = ex.Message
                        });
                    }
                }
            }
        }
    }
}
