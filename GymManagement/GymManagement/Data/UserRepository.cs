using System;
using Microsoft.Data.SqlClient;

namespace GymManagement.Data
{
    public class UserRepository
    {
        public bool ValidateLogin(string username, string password)
        {
            using (SqlConnection con = new SqlConnection(DatabaseConfig.ConnectionString))
            {
                string query = "SELECT COUNT(*) FROM [User] WHERE Username=@username AND PasswordHash=@password AND Status='Active'";
                
                con.Open();
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@username", username);
                    cmd.Parameters.AddWithValue("@password", password);
                    
                    int count = (int)cmd.ExecuteScalar();
                    return count > 0;
                }
            }
        }
    }
}
