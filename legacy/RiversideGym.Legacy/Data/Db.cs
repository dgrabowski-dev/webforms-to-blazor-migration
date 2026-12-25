using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace RiversideGym.Legacy.Data
{
    /// <summary>
    /// Thin ADO.NET helper in the style the legacy app was written in.
    /// Pages call stored procedures through it directly from their code-behind.
    /// </summary>
    public static class Db
    {
        private static string ConnectionString
        {
            get { return ConfigurationManager.ConnectionStrings["RiversideGym"].ConnectionString; }
        }

        public static DataTable Query(string procedure, params SqlParameter[] parameters)
        {
            using (var connection = new SqlConnection(ConnectionString))
            using (var command = CreateProcedure(connection, procedure, parameters))
            using (var adapter = new SqlDataAdapter(command))
            {
                var table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        public static object Scalar(string procedure, params SqlParameter[] parameters)
        {
            using (var connection = new SqlConnection(ConnectionString))
            using (var command = CreateProcedure(connection, procedure, parameters))
            {
                connection.Open();
                return command.ExecuteScalar();
            }
        }

        public static void Execute(string procedure, params SqlParameter[] parameters)
        {
            using (var connection = new SqlConnection(ConnectionString))
            using (var command = CreateProcedure(connection, procedure, parameters))
            {
                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        /// <summary>Runs a fixed SQL statement (no user input) and returns the result.</summary>
        public static DataTable QueryText(string sql)
        {
            using (var connection = new SqlConnection(ConnectionString))
            using (var command = new SqlCommand(sql, connection))
            using (var adapter = new SqlDataAdapter(command))
            {
                var table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        private static SqlCommand CreateProcedure(SqlConnection connection, string procedure, SqlParameter[] parameters)
        {
            var command = new SqlCommand(procedure, connection) { CommandType = CommandType.StoredProcedure };
            if (parameters != null)
            {
                command.Parameters.AddRange(parameters);
            }
            return command;
        }
    }
}
