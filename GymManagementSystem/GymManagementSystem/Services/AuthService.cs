using GymManagementSystem.Database;
using GymManagementSystem.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Threading.Tasks;

namespace GymManagementSystem.Services
{
    /// <summary>
    /// Handles all authentication business logic:
    /// – Login (fetch user -> verify plain text password -> check active flag).
    /// </summary>
    public static class AuthService
    {
        // ---------------------------------------------------------------
        // LoginAsync
        // ---------------------------------------------------------------
        /// <summary>
        /// Authenticates a user by username and password.
        /// </summary>
        public static async Task<(UserModel? User, string Error)> LoginAsync(
            string username,
            string plainPassword)
        {
            try
            {
                return await Task.Run<(UserModel? User, string Error)>(() =>
                {
                    const string sql = @"
                        SELECT UserID, Username, PasswordHash, FullName, Role, Status, CreatedAt, LastLogin
                        FROM   [User]
                        WHERE  Username = @Username AND PasswordHash = @Password AND Status = 'Active'";

                    var parameters = new[]
                    {
                        new SqlParameter("@Username", username.Trim()),
                        new SqlParameter("@Password", plainPassword)
                    };

                    using var reader = DatabaseHelper.ExecuteReader(
                        sql, parameters, out _);

                    if (!reader.Read())
                    {
                        return (null, "Invalid Username or Password.");
                    }

                    var user = new UserModel
                    {
                        UserID = reader.GetInt32(reader.GetOrdinal("UserID")),
                        Username = reader.GetString(reader.GetOrdinal("Username")),
                        PasswordHash = reader.GetString(reader.GetOrdinal("PasswordHash")),
                        FullName = reader.GetString(reader.GetOrdinal("FullName")),
                        Role = reader.GetString(reader.GetOrdinal("Role")),
                        Status = reader.GetString(reader.GetOrdinal("Status")),
                        CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
                        LastLogin = reader.IsDBNull(reader.GetOrdinal("LastLogin"))
                                       ? null
                                       : reader.GetDateTime(reader.GetOrdinal("LastLogin"))
                    };

                    return (user, string.Empty);
                });
            }
            catch (SqlException)
            {
                return (null, "Database connection failed. Please check your connection and try again.");
            }
            catch (Exception)
            {
                return (null, "An unexpected error occurred. Please try again.");
            }
        }
    }
}
