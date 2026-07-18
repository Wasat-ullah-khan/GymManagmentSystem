using Microsoft.Data.SqlClient;

namespace GymManagementSystem.Database
{
    /// <summary>
    /// Centralised database helper.
    /// Provides reusable methods for opening connections and executing
    /// parameterised SQL commands against the GymManagementSystem database.
    ///
    /// IMPORTANT: The connection string is kept here as the single source
    /// of truth.  Do NOT scatter raw connection strings across the codebase.
    /// </summary>
    public static class DatabaseHelper
    {
        // ---------------------------------------------------------------
        // Connection string — matches the SQL Server instance provided.
        // ---------------------------------------------------------------
        private const string ConnectionString =
            "Server=DESKTOP-FQNP6IB;" +
            "Database=GymManagementDB;" +
            "Integrated Security=True;" +
            "Encrypt=True;" +
            "TrustServerCertificate=True;";

        // ---------------------------------------------------------------
        // GetConnection
        // ---------------------------------------------------------------
        /// <summary>
        /// Opens and returns a new <see cref="SqlConnection"/>.
        /// The caller is responsible for disposing it (use <c>using</c>).
        /// </summary>
        public static SqlConnection GetConnection()
        {
            var connection = new SqlConnection(ConnectionString);
            connection.Open();
            return connection;
        }

        // ---------------------------------------------------------------
        // TestConnection
        // ---------------------------------------------------------------
        /// <summary>
        /// Tries to open a connection.  Returns <c>true</c> if successful.
        /// Useful for displaying a meaningful error at startup.
        /// </summary>
        public static bool TestConnection(out string errorMessage)
        {
            errorMessage = string.Empty;
            try
            {
                using var conn = GetConnection();
                return true;
            }
            catch (SqlException ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

        // ---------------------------------------------------------------
        // ExecuteNonQuery
        // ---------------------------------------------------------------
        /// <summary>
        /// Executes an INSERT / UPDATE / DELETE statement.
        /// </summary>
        /// <param name="sql">Parameterised SQL text.</param>
        /// <param name="parameters">Optional <see cref="SqlParameter"/> array.</param>
        /// <returns>Number of rows affected.</returns>
        public static int ExecuteNonQuery(string sql, SqlParameter[]? parameters = null)
        {
            using var conn = GetConnection();
            using var cmd  = new SqlCommand(sql, conn);

            if (parameters != null)
                cmd.Parameters.AddRange(parameters);

            return cmd.ExecuteNonQuery();
        }

        // ---------------------------------------------------------------
        // ExecuteScalar
        // ---------------------------------------------------------------
        /// <summary>
        /// Executes a query and returns the first column of the first row.
        /// Returns <c>null</c> if no rows are found.
        /// </summary>
        public static object? ExecuteScalar(string sql, SqlParameter[]? parameters = null)
        {
            using var conn = GetConnection();
            using var cmd  = new SqlCommand(sql, conn);

            if (parameters != null)
                cmd.Parameters.AddRange(parameters);

            var result = cmd.ExecuteScalar();
            return (result == DBNull.Value) ? null : result;
        }

        // ---------------------------------------------------------------
        // ExecuteReader
        // ---------------------------------------------------------------
        /// <summary>
        /// Executes a SELECT and returns an open <see cref="SqlDataReader"/>.
        /// The caller MUST dispose both the reader and the connection.
        /// Use the overload with the Action callback when possible.
        /// </summary>
        public static SqlDataReader ExecuteReader(
            string sql,
            SqlParameter[]? parameters,
            out SqlConnection openConnection)
        {
            openConnection = GetConnection();
            var cmd = new SqlCommand(sql, openConnection);

            if (parameters != null)
                cmd.Parameters.AddRange(parameters);

            // CommandBehavior.CloseConnection closes the connection when
            // the reader is disposed.
            return cmd.ExecuteReader(System.Data.CommandBehavior.CloseConnection);
        }
    }
}
