using System;
using MySql.Data.MySqlClient;

namespace tagUMpay
{
    public static class DatabaseHelper
    {
        // Update Server, Port, Uid, or Pwd to match your local MySQL configuration.
        private static readonly string ConnectionString =
    "Server=localhost;Port=3306;Database=tagumpaydb;Uid=tagumpay_app;Pwd=tagumpay123;AllowPublicKeyRetrieval=True;SslMode=Preferred;";
 
        public static MySqlConnection GetConnection()
        {
            MySqlConnection connection = new MySqlConnection(ConnectionString);
            connection.Open();
            return connection;
        }

        public static Admin GetAdminByUsername(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
                return null;

            const string query = @"
                SELECT a.adminId, u.userId, u.username, u.passwordHash
                FROM adminstb a
                INNER JOIN userstb u ON a.userId = u.userId
                WHERE u.username = @username AND u.role = 'Admin'
                LIMIT 1;";

            using (MySqlConnection conn = GetConnection())
            using (MySqlCommand cmd = new MySqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@username", username.Trim());

                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new Admin
                        {
                            AdminId = reader.GetInt32("adminId"),
                            UserId = reader.GetInt32("userId"),
                            Username = reader.GetString("username"),
                            PasswordHash = reader.GetString("passwordHash")
                        };
                    }
                }
            }

            return null;
        }
    }
}