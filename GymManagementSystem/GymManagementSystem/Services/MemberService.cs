using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using GymManagementSystem.Database;
using GymManagementSystem.Models;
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

        public static async Task<bool> AddMemberAsync(MemberModel member)
        {
            return await Task.Run(() =>
            {
                string query = @"INSERT INTO Member 
                                 (FirstName, LastName, Gender, DateOfBirth, Phone, Email, CNIC, JoinDate, PhotoPath, FingerprintTemplate, FaceEncoding, FaceEnrolledAt, Status, CreatedAt) 
                                 VALUES 
                                 (@FirstName, @LastName, @Gender, @DateOfBirth, @Phone, @Email, @CNIC, @JoinDate, @PhotoPath, @FingerprintTemplate, @FaceEncoding, @FaceEnrolledAt, @Status, @CreatedAt)";

                var fingerprintParam = new SqlParameter("@FingerprintTemplate", SqlDbType.VarBinary, -1);
                fingerprintParam.Value = member.FingerprintTemplate ?? (object)DBNull.Value;

                var faceParam = new SqlParameter("@FaceEncoding", SqlDbType.VarBinary, -1);
                faceParam.Value = member.FaceEncoding ?? (object)DBNull.Value;

                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@FirstName", member.FirstName),
                    new SqlParameter("@LastName", member.LastName),
                    new SqlParameter("@Gender", member.Gender),
                    new SqlParameter("@DateOfBirth", member.DateOfBirth),
                    new SqlParameter("@Phone", member.Phone),
                    new SqlParameter("@Email", member.Email ?? (object)DBNull.Value),
                    new SqlParameter("@CNIC", member.CNIC ?? (object)DBNull.Value),
                    new SqlParameter("@JoinDate", member.JoinDate),
                    new SqlParameter("@PhotoPath", member.PhotoPath ?? (object)DBNull.Value),
                    fingerprintParam,
                    faceParam,
                    new SqlParameter("@FaceEnrolledAt", member.FaceEnrolledAt ?? (object)DBNull.Value),
                    new SqlParameter("@Status", member.Status),
                    new SqlParameter("@CreatedAt", member.CreatedAt)
                };

                int rowsAffected = DatabaseHelper.ExecuteNonQuery(query, parameters);
                return rowsAffected > 0;
            });
        }

        public static async Task<DataTable> SearchMembersAsync(string searchQuery, string statusFilter, string genderFilter, string sortBy)
        {
            return await Task.Run(() =>
            {
                string query = @"SELECT 
                                    MemberID, 
                                    FirstName + ' ' + LastName AS Name, 
                                    Gender,
                                    CONVERT(VARCHAR(10), DateOfBirth, 101) AS DateOfBirth,
                                    Phone, 
                                    Email,
                                    CNIC,
                                    CONVERT(VARCHAR(10), JoinDate, 101) AS JoinDate, 
                                    Status,
                                    PhotoPath
                                 FROM Member 
                                 WHERE 1=1";

                using var conn = DatabaseHelper.GetConnection();
                using var cmd = new SqlCommand();
                cmd.Connection = conn;

                if (!string.IsNullOrWhiteSpace(searchQuery))
                {
                    query += " AND (FirstName LIKE @Search OR LastName LIKE @Search OR Phone LIKE @Search OR Email LIKE @Search OR CNIC LIKE @Search OR CAST(MemberID AS VARCHAR) LIKE @Search)";
                    cmd.Parameters.AddWithValue("@Search", $"%{searchQuery.Trim()}%");
                }

                if (statusFilter != "All")
                {
                    query += " AND Status = @Status";
                    cmd.Parameters.AddWithValue("@Status", statusFilter);
                }

                if (genderFilter != "All")
                {
                    query += " AND Gender = @Gender";
                    cmd.Parameters.AddWithValue("@Gender", genderFilter);
                }

                // Sorting
                switch (sortBy)
                {
                    case "Oldest First":
                        query += " ORDER BY MemberID ASC";
                        break;
                    case "Name A-Z":
                        query += " ORDER BY FirstName ASC, LastName ASC";
                        break;
                    case "Name Z-A":
                        query += " ORDER BY FirstName DESC, LastName DESC";
                        break;
                    case "Join Date Newest":
                        query += " ORDER BY JoinDate DESC, MemberID DESC";
                        break;
                    case "Join Date Oldest":
                        query += " ORDER BY JoinDate ASC, MemberID ASC";
                        break;
                    case "Newest First":
                    default:
                        query += " ORDER BY MemberID DESC";
                        break;
                }

                cmd.CommandText = query;
                using var adapter = new SqlDataAdapter(cmd);
                var dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            });
        }

        public static async Task<MemberModel?> GetMemberByIdAsync(int memberId)
        {
            return await Task.Run(() =>
            {
                string query = "SELECT * FROM Member WHERE MemberID = @MemberID";
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@MemberID", memberId)
                };

                using var conn = DatabaseHelper.GetConnection();
                using var cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddRange(parameters);
                
                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return new MemberModel
                    {
                        MemberID = Convert.ToInt32(reader["MemberID"]),
                        FirstName = reader["FirstName"].ToString() ?? "",
                        LastName = reader["LastName"].ToString() ?? "",
                        Gender = reader["Gender"].ToString() ?? "Male",
                        DateOfBirth = Convert.ToDateTime(reader["DateOfBirth"]),
                        Phone = reader["Phone"].ToString() ?? "",
                        Email = reader["Email"] == DBNull.Value ? null : reader["Email"].ToString(),
                        CNIC = reader["CNIC"] == DBNull.Value ? null : reader["CNIC"].ToString(),
                        JoinDate = Convert.ToDateTime(reader["JoinDate"]),
                        PhotoPath = reader["PhotoPath"] == DBNull.Value ? null : reader["PhotoPath"].ToString(),
                        FingerprintTemplate = reader["FingerprintTemplate"] == DBNull.Value ? null : (byte[])reader["FingerprintTemplate"],
                        FaceEncoding = reader["FaceEncoding"] == DBNull.Value ? null : (byte[])reader["FaceEncoding"],
                        FaceEnrolledAt = reader["FaceEnrolledAt"] == DBNull.Value ? null : (DateTime?)Convert.ToDateTime(reader["FaceEnrolledAt"]),
                        Status = reader["Status"].ToString() ?? "Active",
                        CreatedAt = Convert.ToDateTime(reader["CreatedAt"]),
                        UpdatedAt = reader["UpdatedAt"] == DBNull.Value ? null : (DateTime?)Convert.ToDateTime(reader["UpdatedAt"])
                    };
                }
                return null;
            });
        }

        public static async Task<bool> UpdateMemberAsync(MemberModel member)
        {
            return await Task.Run(() =>
            {
                string query = @"UPDATE Member SET 
                                    FirstName = @FirstName, 
                                    LastName = @LastName, 
                                    Gender = @Gender, 
                                    DateOfBirth = @DateOfBirth, 
                                    Phone = @Phone, 
                                    Email = @Email, 
                                    CNIC = @CNIC, 
                                    JoinDate = @JoinDate, 
                                    PhotoPath = @PhotoPath, 
                                    FingerprintTemplate = @FingerprintTemplate,
                                    FaceEncoding = @FaceEncoding,
                                    FaceEnrolledAt = @FaceEnrolledAt,
                                    Status = @Status, 
                                    UpdatedAt = @UpdatedAt 
                                 WHERE MemberID = @MemberID";

                var fingerprintParam = new SqlParameter("@FingerprintTemplate", SqlDbType.VarBinary, -1);
                fingerprintParam.Value = member.FingerprintTemplate ?? (object)DBNull.Value;

                var faceParam = new SqlParameter("@FaceEncoding", SqlDbType.VarBinary, -1);
                faceParam.Value = member.FaceEncoding ?? (object)DBNull.Value;

                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@FirstName", member.FirstName),
                    new SqlParameter("@LastName", member.LastName),
                    new SqlParameter("@Gender", member.Gender),
                    new SqlParameter("@DateOfBirth", member.DateOfBirth),
                    new SqlParameter("@Phone", member.Phone),
                    new SqlParameter("@Email", member.Email ?? (object)DBNull.Value),
                    new SqlParameter("@CNIC", member.CNIC ?? (object)DBNull.Value),
                    new SqlParameter("@JoinDate", member.JoinDate),
                    new SqlParameter("@PhotoPath", member.PhotoPath ?? (object)DBNull.Value),
                    fingerprintParam,
                    faceParam,
                    new SqlParameter("@FaceEnrolledAt", member.FaceEnrolledAt ?? (object)DBNull.Value),
                    new SqlParameter("@Status", member.Status),
                    new SqlParameter("@UpdatedAt", DateTime.Now),
                    new SqlParameter("@MemberID", member.MemberID)
                };

                int rowsAffected = DatabaseHelper.ExecuteNonQuery(query, parameters);
                return rowsAffected > 0;
            });
        }

        /// <summary>
        /// Returns all members that have a face encoding stored.
        /// Used by facial recognition matching.
        /// </summary>
        public static async Task<List<MemberModel>> GetMembersWithFaceEncodingAsync()
        {
            return await Task.Run(() =>
            {
                string query = @"SELECT MemberID, FirstName, LastName, Status, FaceEncoding
                                 FROM Member
                                 WHERE FaceEncoding IS NOT NULL AND Status = 'Active'";

                var members = new List<MemberModel>();

                using var conn = DatabaseHelper.GetConnection();
                using var cmd = new SqlCommand(query, conn);
                using var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    members.Add(new MemberModel
                    {
                        MemberID  = Convert.ToInt32(reader["MemberID"]),
                        FirstName = reader["FirstName"].ToString() ?? "",
                        LastName  = reader["LastName"].ToString() ?? "",
                        Status    = reader["Status"].ToString() ?? "Active",
                        FaceEncoding = (byte[])reader["FaceEncoding"]
                    });
                }

                return members;
            });
        }

        public static async Task<bool> DeleteMemberAsync(int memberId)
        {
            return await Task.Run(() =>
            {
                string query = "DELETE FROM Member WHERE MemberID = @MemberID";
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@MemberID", memberId)
                };
                int rowsAffected = DatabaseHelper.ExecuteNonQuery(query, parameters);
                return rowsAffected > 0;
            });
        }
    }
}
