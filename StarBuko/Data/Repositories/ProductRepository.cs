using MySql.Data.MySqlClient;
using StarBuko.Models.Domain;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace StarBuko.Data.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly DatabaseContext _context;

        public ProductRepository(DatabaseContext context)
        {
            _context = context;
        }

        public async Task<List<Product>> GetAllProductsAsync()
        {
            var products = new List<Product>();

            try
            {
                using (var connection = _context.GetConnection())
                {
                    await connection.OpenAsync();

                    string query = "SELECT ProductId, ProductName, Price, Description, ImagePath, IsActive, CreatedDate, UpdatedDate FROM Products WHERE IsActive = 1";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                products.Add(new Product
                                {
                                    ProductId = reader.GetInt32(0),
                                    ProductName = reader.GetString(1),
                                    Price = reader.GetDecimal(2),
                                    Description = reader.IsDBNull(3) ? "" : reader.GetString(3),
                                    ImagePath = reader.IsDBNull(4) ? "" : reader.GetString(4),
                                    IsActive = reader.GetBoolean(5),
                                    CreatedDate = reader.GetDateTime(6),
                                    UpdatedDate = reader.GetDateTime(7)
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving products: {ex.Message}", ex);
            }

            return products;
        }

        public async Task<Product> GetProductByIdAsync(int productId)
        {
            try
            {
                using (var connection = _context.GetConnection())
                {
                    await connection.OpenAsync();

                    string query = "SELECT ProductId, ProductName, Price, Description, ImagePath, IsActive, CreatedDate, UpdatedDate FROM Products WHERE ProductId = @ProductId";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ProductId", productId);

                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                return new Product
                                {
                                    ProductId = reader.GetInt32(0),
                                    ProductName = reader.GetString(1),
                                    Price = reader.GetDecimal(2),
                                    Description = reader.IsDBNull(3) ? "" : reader.GetString(3),
                                    ImagePath = reader.IsDBNull(4) ? "" : reader.GetString(4),
                                    IsActive = reader.GetBoolean(5),
                                    CreatedDate = reader.GetDateTime(6),
                                    UpdatedDate = reader.GetDateTime(7)
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving product: {ex.Message}", ex);
            }

            return null;
        }

        public async Task<int> AddProductAsync(Product product)
        {
            try
            {
                using (var connection = _context.GetConnection())
                {
                    await connection.OpenAsync();

                    string query = "INSERT INTO Products (ProductName, Price, Description, ImagePath, IsActive, CreatedDate, UpdatedDate) " +
                                   "VALUES (@ProductName, @Price, @Description, @ImagePath, @IsActive, NOW(), NOW())";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ProductName", product.ProductName);
                        command.Parameters.AddWithValue("@Price", product.Price);
                        command.Parameters.AddWithValue("@Description", string.IsNullOrEmpty(product.Description) ? "" : product.Description);
                        command.Parameters.AddWithValue("@ImagePath", string.IsNullOrEmpty(product.ImagePath) ? "" : product.ImagePath);
                        command.Parameters.AddWithValue("@IsActive", product.IsActive);

                        await command.ExecuteNonQueryAsync();

                        using (var lastIdCommand = new MySqlCommand("SELECT LAST_INSERT_ID()", connection))
                        {
                            var result = await lastIdCommand.ExecuteScalarAsync();
                            return Convert.ToInt32(result);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error adding product: {ex.Message}", ex);
            }
        }

        public async Task<bool> UpdateProductAsync(Product product)
        {
            try
            {
                using (var connection = _context.GetConnection())
                {
                    await connection.OpenAsync();

                    string query = "UPDATE Products SET ProductName = @ProductName, Price = @Price, Description = @Description, " +
                                   "ImagePath = @ImagePath, IsActive = @IsActive, UpdatedDate = NOW() WHERE ProductId = @ProductId";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ProductId", product.ProductId);
                        command.Parameters.AddWithValue("@ProductName", product.ProductName);
                        command.Parameters.AddWithValue("@Price", product.Price);
                        command.Parameters.AddWithValue("@Description", string.IsNullOrEmpty(product.Description) ? "" : product.Description);
                        command.Parameters.AddWithValue("@ImagePath", string.IsNullOrEmpty(product.ImagePath) ? "" : product.ImagePath);
                        command.Parameters.AddWithValue("@IsActive", product.IsActive);

                        int result = await command.ExecuteNonQueryAsync();
                        return result > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error updating product: {ex.Message}", ex);
            }
        }

        public async Task<bool> DeleteProductAsync(int productId)
        {
            try
            {
                using (var connection = _context.GetConnection())
                {
                    await connection.OpenAsync();

                    string query = "DELETE FROM Products WHERE ProductId = @ProductId";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ProductId", productId);

                        int result = await command.ExecuteNonQueryAsync();
                        return result > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error deleting product: {ex.Message}", ex);
            }
        }
    }
}