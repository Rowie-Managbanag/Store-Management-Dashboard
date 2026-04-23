using MySql.Data.MySqlClient;
using StarBuko.Models.Domain;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace StarBuko.Data.Repositories
{
    public class TransactionRepository : ITransactionRepository
    {
        private readonly DatabaseContext _context;

        public TransactionRepository(DatabaseContext context)
        {
            _context = context;
        }

        public async Task<List<Transaction>> GetAllTransactionsAsync()
        {
            var transactions = new List<Transaction>();

            try
            {
                using (var connection = _context.GetConnection())
                {
                    await connection.OpenAsync();

                    string query = "SELECT TransactionId, UserId, TransactionDate, TotalAmount, AmountTendered, ChangeAmount FROM Transactions";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                transactions.Add(new Transaction
                                {
                                    TransactionId = reader.GetInt32(0),
                                    UserId = reader.GetInt32(1),
                                    TransactionDate = reader.GetDateTime(2),
                                    TotalAmount = reader.GetDecimal(3),
                                    AmountTendered = reader.GetDecimal(4),
                                    ChangeAmount = reader.GetDecimal(5)
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving transactions: {ex.Message}", ex);
            }

            return transactions;
        }

        public async Task<Transaction> GetTransactionByIdAsync(int transactionId)
        {
            try
            {
                using (var connection = _context.GetConnection())
                {
                    await connection.OpenAsync();

                    string query = "SELECT TransactionId, UserId, TransactionDate, TotalAmount, AmountTendered, ChangeAmount FROM Transactions WHERE TransactionId = @TransactionId";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@TransactionId", transactionId);

                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                return new Transaction
                                {
                                    TransactionId = reader.GetInt32(0),
                                    UserId = reader.GetInt32(1),
                                    TransactionDate = reader.GetDateTime(2),
                                    TotalAmount = reader.GetDecimal(3),
                                    AmountTendered = reader.GetDecimal(4),
                                    ChangeAmount = reader.GetDecimal(5)
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving transaction: {ex.Message}", ex);
            }

            return null;
        }

        public async Task<List<Transaction>> GetTransactionsByUserIdAsync(int userId)
        {
            var transactions = new List<Transaction>();

            try
            {
                using (var connection = _context.GetConnection())
                {
                    await connection.OpenAsync();

                    string query = "SELECT TransactionId, UserId, TransactionDate, TotalAmount, AmountTendered, ChangeAmount FROM Transactions WHERE UserId = @UserId ORDER BY TransactionDate DESC";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@UserId", userId);

                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                transactions.Add(new Transaction
                                {
                                    TransactionId = reader.GetInt32(0),
                                    UserId = reader.GetInt32(1),
                                    TransactionDate = reader.GetDateTime(2),
                                    TotalAmount = reader.GetDecimal(3),
                                    AmountTendered = reader.GetDecimal(4),
                                    ChangeAmount = reader.GetDecimal(5)
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving user transactions: {ex.Message}", ex);
            }

            return transactions;
        }

        public async Task<List<Transaction>> GetTransactionsByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            var transactions = new List<Transaction>();

            try
            {
                using (var connection = _context.GetConnection())
                {
                    await connection.OpenAsync();

                    string query = "SELECT TransactionId, UserId, TransactionDate, TotalAmount, AmountTendered, ChangeAmount FROM Transactions WHERE TransactionDate BETWEEN @StartDate AND @EndDate ORDER BY TransactionDate DESC";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@StartDate", startDate);
                        command.Parameters.AddWithValue("@EndDate", endDate);

                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                transactions.Add(new Transaction
                                {
                                    TransactionId = reader.GetInt32(0),
                                    UserId = reader.GetInt32(1),
                                    TransactionDate = reader.GetDateTime(2),
                                    TotalAmount = reader.GetDecimal(3),
                                    AmountTendered = reader.GetDecimal(4),
                                    ChangeAmount = reader.GetDecimal(5)
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving transactions by date range: {ex.Message}", ex);
            }

            return transactions;
        }

        public async Task<int> AddTransactionAsync(Transaction transaction)
        {
            try
            {
                using (var connection = _context.GetConnection())
                {
                    await connection.OpenAsync();

                    string query = "INSERT INTO Transactions (UserId, TransactionDate, TotalAmount, AmountTendered, ChangeAmount) " +
                                   "VALUES (@UserId, NOW(), @TotalAmount, @AmountTendered, @ChangeAmount); " +
                                   "SELECT LAST_INSERT_ID();";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@UserId", transaction.UserId);
                        command.Parameters.AddWithValue("@TotalAmount", transaction.TotalAmount);
                        command.Parameters.AddWithValue("@AmountTendered", transaction.AmountTendered);
                        command.Parameters.AddWithValue("@ChangeAmount", transaction.ChangeAmount);

                        var result = await command.ExecuteScalarAsync();
                        return Convert.ToInt32(result);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error adding transaction: {ex.Message}", ex);
            }
        }

        public async Task<bool> AddTransactionItemAsync(TransactionItem item)
        {
            try
            {
                using (var connection = _context.GetConnection())
                {
                    await connection.OpenAsync();

                    string query = "INSERT INTO TransactionItems (TransactionId, ProductId, Quantity, Size, UnitPrice, TotalPrice) " +
                                   "VALUES (@TransactionId, @ProductId, @Quantity, @Size, @UnitPrice, @TotalPrice)";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@TransactionId", item.TransactionId);
                        command.Parameters.AddWithValue("@ProductId", item.ProductId);
                        command.Parameters.AddWithValue("@Quantity", item.Quantity);
                        command.Parameters.AddWithValue("@Size", string.IsNullOrEmpty(item.Size) ? "" : item.Size);
                        command.Parameters.AddWithValue("@UnitPrice", item.UnitPrice);
                        command.Parameters.AddWithValue("@TotalPrice", item.TotalPrice);

                        int result = await command.ExecuteNonQueryAsync();
                        return result > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error adding transaction item: {ex.Message}", ex);
            }
        }

        public async Task<List<TransactionItem>> GetTransactionItemsAsync(int transactionId)
        {
            var items = new List<TransactionItem>();

            try
            {
                using (var connection = _context.GetConnection())
                {
                    await connection.OpenAsync();

                    string query = "SELECT TransactionItemId, TransactionId, ProductId, Quantity, Size, UnitPrice, TotalPrice FROM TransactionItems WHERE TransactionId = @TransactionId";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@TransactionId", transactionId);

                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                items.Add(new TransactionItem
                                {
                                    TransactionItemId = reader.GetInt32(0),
                                    TransactionId = reader.GetInt32(1),
                                    ProductId = reader.GetInt32(2),
                                    Quantity = reader.GetInt32(3),
                                    Size = reader.IsDBNull(4) ? "" : reader.GetString(4),
                                    UnitPrice = reader.GetDecimal(5),
                                    TotalPrice = reader.GetDecimal(6)
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving transaction items: {ex.Message}", ex);
            }

            return items;
        }
    }
}