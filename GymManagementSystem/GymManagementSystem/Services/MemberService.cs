using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using GymManagementSystem.Database;
using Microsoft.Data.SqlClient;

namespace GymManagementSystem.Services
{
    public static class MemberService
    {
        public static async Task<int> GetTotalMembersCountAsync()
        {
            return await Task.Run(() =>
            {
                string query = "SELECT COUNT(*) FROM Member";
                object? result = DatabaseHelper.ExecuteScalar(query);
                return result != null ? Convert.ToInt32(result) : 0;
            });
        }

        public static async Task<int> GetActiveMembersCountAsync()
        {
            return await Task.Run(() =>
            {
                string query = "SELECT COUNT(*) FROM Member WHERE Status='Active'";
                object? result = DatabaseHelper.ExecuteScalar(query);
                return result != null ? Convert.ToInt32(result) : 0;
            });
        }

        public static async Task<int> GetInactiveMembersCountAsync()
        {
            return await Task.Run(() =>
            {
                string query = "SELECT COUNT(*) FROM Member WHERE Status='Inactive'";
                object? result = DatabaseHelper.ExecuteScalar(query);
                return result != null ? Convert.ToInt32(result) : 0;
            });
        }

        public static async Task<int> GetNewMembersThisMonthCountAsync()
        {
            return await Task.Run(() =>
            {
                string query = "SELECT COUNT(*) FROM Member WHERE MONTH(JoinDate) = MONTH(GETDATE()) AND YEAR(JoinDate) = YEAR(GETDATE())";
                object? result = DatabaseHelper.ExecuteScalar(query);
                return result != null ? Convert.ToInt32(result) : 0;
            });
        }

        public static async Task<DataTable> GetRecentMembersAsync(int count)
        {
            return await Task.Run(() =>
            {
                string query = $@"SELECT TOP {count} 
                                    MemberID, 
                                    FirstName + ' ' + LastName AS Name, 
                                    Phone, 
                                    CONVERT(VARCHAR(10), JoinDate, 101) AS JoinDate, 
                                    Status 
                                  FROM Member 
                                  ORDER BY MemberID DESC";

                using var conn = DatabaseHelper.GetConnection();
                using var adapter = new SqlDataAdapter(query, conn);
                var dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            });
        }
    }
}
