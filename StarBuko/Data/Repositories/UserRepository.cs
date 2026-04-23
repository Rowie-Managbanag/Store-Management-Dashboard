using MySql.Data.MySqlClient;
using StarBuko.Models.Domain;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace StarBuko.Data.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly DatabaseContext _context;

        public UserRepository(DatabaseContext context)
        {
            _context = context;
        }

        public async Task<List<User>> GetAllUsersAsync()
        {
            var users = new List<User>();

            try
            {
                using (var connection = _context.GetConnection())
                {
                    await connection.OpenAsync();

                    string query = "SELECT UserId, Username, Password, FullName, Role, IsActive, CreatedDate, UpdatedDate FROM Users";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                users.Add(new User
                                {
                                    UserId = reader.GetInt32(0),
                                    Username = reader.GetString(1),
                                    Password = reader.GetString(2),
                                    FullName = reader.GetString(3),
                                    Role = reader.GetString(4),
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
                throw new Exception($"Error retrieving all users: {ex.Message}", ex);
            }

            return users;
        }

        public async Task<User> GetUserByIdAsync(int userId)
        {
            try
            {
                using (var connection = _context.GetConnection())
                {
                    await connection.OpenAsync();

                    string query = "SELECT UserId, Username, Password, FullName, Role, IsActive, CreatedDate, UpdatedDate FROM Users WHERE UserId = @UserId";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@UserId", userId);

                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                return new User
                                {
                                    UserId = reader.GetInt32(0),
                                    Username = reader.GetString(1),
                                    Password = reader.GetString(2),
                                    FullName = reader.GetString(3),
                                    Role = reader.GetString(4),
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
                throw new Exception($"Error retrieving user by id: {ex.Message}", ex);
            }

            return null;
        }

        public async Task<User> GetUserByUsernameAsync(string username)
        {
            try
            {
                using (var connection = _context.GetConnection())
                {
                    await connection.OpenAsync();

                    string query = "SELECT UserId, Username, Password, FullName, Role, IsActive, CreatedDate, UpdatedDate FROM Users WHERE Username = @Username";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Username", username);

                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                return new User
                                {
                                    UserId = reader.GetInt32(0),
                                    Username = reader.GetString(1),
                                    Password = reader.GetString(2),
                                    FullName = reader.GetString(3),
                                    Role = reader.GetString(4),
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
                throw new Exception($"Error retrieving user by username: {ex.Message}", ex);
            }

            return null;
        }

        public async Task<bool> ValidateUserAsync(string username, string password)
        {
            try
            {
                var user = await GetUserByUsernameAsync(username);
                return user != null && user.Password == password && user.IsActive;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error validating user: {ex.Message}", ex);
            }
        }

        public async Task<int> AddUserAsync(User user)
        {
            try
            {
                using (var connection = _context.GetConnection())
                {
                    await connection.OpenAsync();

                    string query = "INSERT INTO Users (Username, Password, FullName, Role, IsActive, CreatedDate, UpdatedDate) " +
                                   "VALUES (@Username, @Password, @FullName, @Role, @IsActive, NOW(), NOW()); " +
                                   "SELECT LAST_INSERT_ID();";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Username", user.Username);
                        command.Parameters.AddWithValue("@Password", user.Password);
                        command.Parameters.AddWithValue("@FullName", user.FullName);
                        command.Parameters.AddWithValue("@Role", user.Role);
                        command.Parameters.AddWithValue("@IsActive", user.IsActive);

                        var result = await command.ExecuteScalarAsync();
                        return Convert.ToInt32(result);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error adding user: {ex.Message}", ex);
            }
        }

        public async Task<bool> UpdateUserAsync(User user)
        {
            try
            {
                using (var connection = _context.GetConnection())
                {
                    await connection.OpenAsync();

                    string query = "UPDATE Users SET Username = @Username, Password = @Password, FullName = @FullName, " +
                                   "Role = @Role, IsActive = @IsActive, UpdatedDate = NOW() WHERE UserId = @UserId";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@UserId", user.UserId);
                        command.Parameters.AddWithValue("@Username", user.Username);
                        command.Parameters.AddWithValue("@Password", user.Password);
                        command.Parameters.AddWithValue("@FullName", user.FullName);
                        command.Parameters.AddWithValue("@Role", user.Role);
                        command.Parameters.AddWithValue("@IsActive", user.IsActive);

                        int result = await command.ExecuteNonQueryAsync();
                        return result > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error updating user: {ex.Message}", ex);
            }
        }

        public async Task<bool> DeleteUserAsync(int userId)
        {
            try
            {
                using (var connection = _context.GetConnection())
                {
                    await connection.OpenAsync();

                    string query = "DELETE FROM Users WHERE UserId = @UserId";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@UserId", userId);

                        int result = await command.ExecuteNonQueryAsync();
                        return result > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error deleting user: {ex.Message}", ex);
            }
        }
    }
}