using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using GymManagementSystem.Database;
using GymManagementSystem.Models;
using Microsoft.Data.SqlClient;

namespace GymManagementSystem.Services
{
    public static class ExerciseService
    {
        public static async Task<List<ExerciseModel>> GetAllExercisesAsync()
        {
            return await Task.Run(() =>
            {
                var list = new List<ExerciseModel>();
                const string query = "SELECT * FROM Exercise ORDER BY ExerciseName ASC";

                using var conn = DatabaseHelper.GetConnection();
                using var cmd = new SqlCommand(query, conn);
                using var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    list.Add(ReadFromReader(reader));
                }

                return list;
            });
        }

        public static async Task<ExerciseModel?> GetExerciseByIdAsync(int exerciseId)
        {
            return await Task.Run(() =>
            {
                const string query = "SELECT * FROM Exercise WHERE ExerciseID = @ExerciseID";
                var parameters = new[] { new SqlParameter("@ExerciseID", exerciseId) };

                using var conn = DatabaseHelper.GetConnection();
                using var cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddRange(parameters);

                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return ReadFromReader(reader);
                }
                return null;
            });
        }

        public static async Task<DataTable> SearchExercisesAsync(string search, string muscleGroup, string difficulty, string equipment)
        {
            return await Task.Run(() =>
            {
                string query = @"SELECT 
                                    ExerciseID, 
                                    ExerciseName, 
                                    MuscleGroup, 
                                    Difficulty, 
                                    Equipment, 
                                    Instructions, 
                                    VideoURL, 
                                    CASE WHEN IsActive = 1 THEN 'Active' ELSE 'Inactive' END AS Status,
                                    CONVERT(VARCHAR(10), CreatedAt, 101) AS CreatedDate
                                 FROM Exercise 
                                 WHERE 1=1";

                using var conn = DatabaseHelper.GetConnection();
                using var cmd = new SqlCommand();
                cmd.Connection = conn;

                if (!string.IsNullOrWhiteSpace(search))
                {
                    query += " AND (ExerciseName LIKE @Search OR Instructions LIKE @Search)";
                    cmd.Parameters.AddWithValue("@Search", $"%{search.Trim()}%");
                }

                if (muscleGroup != "All")
                {
                    query += " AND MuscleGroup = @MuscleGroup";
                    cmd.Parameters.AddWithValue("@MuscleGroup", muscleGroup);
                }

                if (difficulty != "All")
                {
                    query += " AND Difficulty = @Difficulty";
                    cmd.Parameters.AddWithValue("@Difficulty", difficulty);
                }

                if (equipment != "All")
                {
                    query += " AND Equipment = @Equipment";
                    cmd.Parameters.AddWithValue("@Equipment", equipment);
                }

                query += " ORDER BY ExerciseName ASC";
                cmd.CommandText = query;

                using var adapter = new SqlDataAdapter(cmd);
                var dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            });
        }

        public static async Task<bool> AddExerciseAsync(ExerciseModel exercise)
        {
            return await Task.Run(() =>
            {
                const string query = @"INSERT INTO Exercise 
                                       (ExerciseName, MuscleGroup, Difficulty, Equipment, Instructions, VideoURL, IsActive, CreatedAt) 
                                       VALUES 
                                       (@ExerciseName, @MuscleGroup, @Difficulty, @Equipment, @Instructions, @VideoURL, @IsActive, @CreatedAt)";

                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@ExerciseName", exercise.ExerciseName.Trim()),
                    new SqlParameter("@MuscleGroup", exercise.MuscleGroup),
                    new SqlParameter("@Difficulty", exercise.Difficulty),
                    new SqlParameter("@Equipment", exercise.Equipment),
                    new SqlParameter("@Instructions", exercise.Instructions.Trim()),
                    new SqlParameter("@VideoURL", string.IsNullOrWhiteSpace(exercise.VideoURL) ? (object)DBNull.Value : exercise.VideoURL.Trim()),
                    new SqlParameter("@IsActive", exercise.IsActive),
                    new SqlParameter("@CreatedAt", exercise.CreatedAt)
                };

                int rowsAffected = DatabaseHelper.ExecuteNonQuery(query, parameters);
                return rowsAffected > 0;
            });
        }

        public static async Task<bool> UpdateExerciseAsync(ExerciseModel exercise)
        {
            return await Task.Run(() =>
            {
                const string query = @"UPDATE Exercise SET 
                                        ExerciseName = @ExerciseName, 
                                        MuscleGroup = @MuscleGroup, 
                                        Difficulty = @Difficulty, 
                                        Equipment = @Equipment, 
                                        Instructions = @Instructions, 
                                        VideoURL = @VideoURL, 
                                        IsActive = @IsActive, 
                                        UpdatedAt = @UpdatedAt 
                                     WHERE ExerciseID = @ExerciseID";

                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@ExerciseName", exercise.ExerciseName.Trim()),
                    new SqlParameter("@MuscleGroup", exercise.MuscleGroup),
                    new SqlParameter("@Difficulty", exercise.Difficulty),
                    new SqlParameter("@Equipment", exercise.Equipment),
                    new SqlParameter("@Instructions", exercise.Instructions.Trim()),
                    new SqlParameter("@VideoURL", string.IsNullOrWhiteSpace(exercise.VideoURL) ? (object)DBNull.Value : exercise.VideoURL.Trim()),
                    new SqlParameter("@IsActive", exercise.IsActive),
                    new SqlParameter("@UpdatedAt", DateTime.Now),
                    new SqlParameter("@ExerciseID", exercise.ExerciseID)
                };

                int rowsAffected = DatabaseHelper.ExecuteNonQuery(query, parameters);
                return rowsAffected > 0;
            });
        }

        public static async Task<bool> DeleteExerciseAsync(int exerciseId)
        {
            return await Task.Run(() =>
            {
                const string query = "DELETE FROM Exercise WHERE ExerciseID = @ExerciseID";
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@ExerciseID", exerciseId)
                };
                int rowsAffected = DatabaseHelper.ExecuteNonQuery(query, parameters);
                return rowsAffected > 0;
            });
        }

        public static async Task<bool> IsExerciseNameUniqueAsync(string name, int excludeId = 0)
        {
            return await Task.Run(() =>
            {
                const string query = "SELECT COUNT(*) FROM Exercise WHERE ExerciseName = @ExerciseName AND ExerciseID <> @ExcludeID";
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@ExerciseName", name.Trim()),
                    new SqlParameter("@ExcludeID", excludeId)
                };
                object? result = DatabaseHelper.ExecuteScalar(query, parameters);
                return result != null && Convert.ToInt32(result) == 0;
            });
        }

        private static ExerciseModel ReadFromReader(SqlDataReader reader)
        {
            return new ExerciseModel
            {
                ExerciseID = Convert.ToInt32(reader["ExerciseID"]),
                ExerciseName = reader["ExerciseName"].ToString() ?? "",
                MuscleGroup = reader["MuscleGroup"].ToString() ?? "",
                Difficulty = reader["Difficulty"].ToString() ?? "Beginner",
                Equipment = reader["Equipment"].ToString() ?? "Body Weight",
                Instructions = reader["Instructions"].ToString() ?? "",
                VideoURL = reader["VideoURL"] == DBNull.Value ? null : reader["VideoURL"].ToString(),
                IsActive = Convert.ToBoolean(reader["IsActive"]),
                CreatedAt = Convert.ToDateTime(reader["CreatedAt"]),
                UpdatedAt = reader["UpdatedAt"] == DBNull.Value ? null : (DateTime?)Convert.ToDateTime(reader["UpdatedAt"])
            };
        }
    }
}
