using Npgsql;
using System;
using System.Data;

namespace FlowerShop
{
    public static class Db
    {
        private const string Host = "localhost";
        private const int Port = 5432;
        private const string Database = "flower shop";
        private const string User = "postgres";
        private const string Password = "Pos1d1mUk0ostra";

        public static string ConnectionString =>
            $"Host={Host};Port={Port};Database={Database};Username={User};Password={Password}";

        public static NpgsqlConnection Open()
        {
            var conn = new NpgsqlConnection(ConnectionString);
            conn.Open();
            return conn;
        }

        public static DataTable Query(string sql, params NpgsqlParameter[] parameters)
        {
            using var conn = Open();
            using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddRange(parameters);

            var dt = new DataTable();
            using var reader = cmd.ExecuteReader();
            dt.Load(reader);
            return dt;
        }

        public static int Execute(string sql, params NpgsqlParameter[] parameters)
        {
            using var conn = Open();
            using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddRange(parameters);
            return cmd.ExecuteNonQuery();
        }

        public static object? Scalar(string sql, params NpgsqlParameter[] parameters)
        {
            using var conn = Open();
            using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddRange(parameters);
            var result = cmd.ExecuteScalar();
            return result == DBNull.Value ? null : result;
        }
    }
}
