using Npgsql;
using System;
using System.Data;
using System.IO;
using System.Text.Json;

namespace FlowerShop
{
    public static class Db
    {
        private static string? _connectionString;

        public static string ConnectionString
        {
            get
            {
                if (_connectionString == null)
                    _connectionString = BuildConnectionString();
                return _connectionString;
            }
        }

        private static string BuildConnectionString()
        {
            var path = Path.Combine(AppContext.BaseDirectory, "appsettings.json");

            if (!File.Exists(path))
            {
                throw new FileNotFoundException(
                    "Файл appsettings.json не найден.\n\n" +
                    "Создайте его в папке проекта по образцу appsettings.example.json " +
                    "и укажите свои параметры подключения к PostgreSQL.",
                    path);
            }

            try
            {
                var json = File.ReadAllText(path);
                var doc = JsonDocument.Parse(json);
                var db = doc.RootElement.GetProperty("Database");

                var host = db.GetProperty("Host").GetString();
                var port = db.GetProperty("Port").GetInt32();
                var name = db.GetProperty("Name").GetString();
                var user = db.GetProperty("User").GetString();
                var pwd = db.GetProperty("Password").GetString();

                return $"Host={host};Port={port};Database={name};Username={user};Password={pwd}";
            }
            catch (Exception ex)
            {
                throw new Exception("Не удалось прочитать appsettings.json: " + ex.Message, ex);
            }
        }

        public static NpgsqlConnection Open()
        {
            var conn = new NpgsqlConnection(ConnectionString);
            conn.Open();

            if (!string.IsNullOrEmpty(Session.Login))
            {
                using var cmd = new NpgsqlCommand($"SET ROLE {Session.Login};", conn);
                cmd.ExecuteNonQuery();
            }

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
