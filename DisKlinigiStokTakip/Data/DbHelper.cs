using System.Data;
using MySql.Data.MySqlClient;

namespace DisKlinigiStokTakip.Data
{
    public static class DbHelper
    {
        // XAMPP varsayılan ayarları (127.0.0.1, kullanıcı: root, şifre: boş)
        private static readonly string ConnectionString =
            "Server=127.0.0.1;Port=3306;Database=dis_klinigi_db;Uid=root;Pwd=;";

        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(ConnectionString);
        }

        public static bool TestConnection(out string hataMesaji)
        {
            try
            {
                using var conn = GetConnection();
                conn.Open();
                hataMesaji = string.Empty;
                return true;
            }
            catch (Exception ex)
            {
                hataMesaji = ex.Message;
                return false;
            }
        }

        public static DataTable Query(string sql, params MySqlParameter[] parameters)
        {
            var table = new DataTable();
            using var conn = GetConnection();
            using var cmd = new MySqlCommand(sql, conn);

            if (parameters.Length > 0)
                cmd.Parameters.AddRange(parameters);

            using var adapter = new MySqlDataAdapter(cmd);
            adapter.Fill(table);
            return table;
        }

        public static int Execute(string sql, params MySqlParameter[] parameters)
        {
            using var conn = GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(sql, conn);

            if (parameters.Length > 0)
                cmd.Parameters.AddRange(parameters);

            return cmd.ExecuteNonQuery();
        }

        public static object? ExecuteScalar(string sql, params MySqlParameter[] parameters)
        {
            using var conn = GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(sql, conn);

            if (parameters.Length > 0)
                cmd.Parameters.AddRange(parameters);

            return cmd.ExecuteScalar();
        }
    }
}