using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace GymManagement.Data
{
    public class MemberRepository
    {
        public int GetTotalMembersCount()
        {
            using (SqlConnection con = new SqlConnection(DatabaseConfig.ConnectionString))
            {
                string query = "SELECT COUNT(*) FROM Member";
                con.Open();
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    return (int)cmd.ExecuteScalar();
                }
            }
        }

        public int GetActiveMembersCount()
        {
            using (SqlConnection con = new SqlConnection(DatabaseConfig.ConnectionString))
            {
                string query = "SELECT COUNT(*) FROM Member WHERE Status='Active'";
                con.Open();
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    return (int)cmd.ExecuteScalar();
                }
            }
        }

        public int GetInactiveMembersCount()
        {
            using (SqlConnection con = new SqlConnection(DatabaseConfig.ConnectionString))
            {
                string query = "SELECT COUNT(*) FROM Member WHERE Status='Inactive'";
                con.Open();
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    return (int)cmd.ExecuteScalar();
                }
            }
        }

        public int GetNewMembersThisMonthCount()
        {
            using (SqlConnection con = new SqlConnection(DatabaseConfig.ConnectionString))
            {
                string query = "SELECT COUNT(*) FROM Member WHERE MONTH(JoinDate) = MONTH(GETDATE()) AND YEAR(JoinDate) = YEAR(GETDATE())";
                con.Open();
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    return (int)cmd.ExecuteScalar();
                }
            }
        }

        public DataTable GetRecentMembers(int count)
        {
            using (SqlConnection con = new SqlConnection(DatabaseConfig.ConnectionString))
            {
                string query = $@"SELECT TOP {count} 
                                    MemberID, 
                                    FirstName + ' ' + LastName AS Name, 
                                    Phone, 
                                    CONVERT(VARCHAR(10), JoinDate, 101) AS JoinDate, 
                                    Status 
                                  FROM Member 
                                  ORDER BY MemberID DESC";

                SqlDataAdapter adapter = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }
    }
}
