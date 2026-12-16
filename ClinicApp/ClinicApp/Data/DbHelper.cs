using MySql.Data.MySqlClient;
using System.Data;

namespace ClinicApp.Data
{
    public static class DbHelper
    {
        // XAMPP varsayılan ayarları: herkeste aynı olmalı
        private static readonly string connectionString =
            "Server=localhost;Database=clinic_db;Uid=root;Pwd=;CharSet=utf8mb4;";

        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }

        // SELECT sorguları için: DataTable döner
        public static DataTable ExecuteQuery(string sql, params MySqlParameter[] parameters)
        {
            using (var conn = GetConnection())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddRange(parameters);
                var table = new DataTable();
                new MySqlDataAdapter(cmd).Fill(table);
                return table;
            }
        }

        // INSERT / UPDATE / DELETE için: etkilenen satır sayısını döner
        public static int ExecuteNonQuery(string sql, params MySqlParameter[] parameters)
        {
            using (var conn = GetConnection())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddRange(parameters);
                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        // Tek değer döndüren sorgular için (COUNT gibi)
        public static object ExecuteScalar(string sql, params MySqlParameter[] parameters)
        {
            using (var conn = GetConnection())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddRange(parameters);
                conn.Open();
                return cmd.ExecuteScalar();
            }
        }
    }
}