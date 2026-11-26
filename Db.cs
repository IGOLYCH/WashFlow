using System.Data;
using MySqlConnector;

namespace WashFlow
{
    /// <summary>Текущая сессия пользователя.</summary>
    public static class Session
    {
        public static int UserId;
        public static string UserName = "";
        public static int RoleId;
        public static string RoleName = "";

        public static bool InRole(params int[] roles) => roles.Contains(RoleId);

        public static void Reset()
        {
            UserId = 0; UserName = ""; RoleId = 0; RoleName = "";
        }
    }

    /// <summary>Доступ к базе данных MySQL. Все запросы параметризованы.</summary>
    public static class Db
    {
        public static string ConnectionString { get; } = LoadConnectionString();

        private static string LoadConnectionString()
        {
            try
            {
                var path = Path.Combine(AppContext.BaseDirectory, "washflow.config");
                if (File.Exists(path))
                {
                    var s = File.ReadAllText(path).Trim();
                    if (s.Length > 0) return s;
                }
            }
            catch { }
            return "Server=127.0.0.1;Port=3306;Database=washflow;User ID=root;Password=;CharSet=utf8mb4;";
        }

        private static MySqlConnection Open()
        {
            var c = new MySqlConnection(ConnectionString);
            c.Open();
            return c;
        }

        private static void Bind(MySqlCommand cmd, (string Name, object? Value)[] ps)
        {
            foreach (var (n, v) in ps) cmd.Parameters.AddWithValue(n, v ?? DBNull.Value);
        }

        public static DataTable Query(string sql, params (string, object?)[] ps)
        {
            using var c = Open();
            using var cmd = new MySqlCommand(sql, c);
            Bind(cmd, ps);
            var dt = new DataTable();
            using var r = cmd.ExecuteReader();
            dt.Load(r);
            return dt;
        }

        public static object? Scalar(string sql, params (string, object?)[] ps)
        {
            using var c = Open();
            using var cmd = new MySqlCommand(sql, c);
            Bind(cmd, ps);
            return cmd.ExecuteScalar();
        }

        public static int Exec(string sql, params (string, object?)[] ps)
        {
            using var c = Open();
            using var cmd = new MySqlCommand(sql, c);
            Bind(cmd, ps);
            return cmd.ExecuteNonQuery();
        }

        public static long Insert(string sql, params (string, object?)[] ps)
        {
            using var c = Open();
            using var cmd = new MySqlCommand(sql + "; SELECT LAST_INSERT_ID();", c);
            Bind(cmd, ps);
            return Convert.ToInt64(cmd.ExecuteScalar());
        }

        public static bool TestConnection(out string error)
        {
            try { using var c = Open(); error = ""; return true; }
            catch (Exception ex) { error = ex.Message; return false; }
        }
    }
}
