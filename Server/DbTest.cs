using Npgsql;
using System;
using System.Collections.Generic;
using System.Text;

namespace Server
{

    class DbTest
    {
        static string connectionString = "Host=localhost;Port=5433;Database=messenger;Username=postgres;Password=pW2mjT8";

        public static bool Login(string login, string password)
        {
            using var conn = new NpgsqlConnection(connectionString);
            conn.Open();

            var cmd = new NpgsqlCommand("SELECT COUNT(*) FROM users WHERE login=@l AND password=@p", conn);

            cmd.Parameters.AddWithValue("l", login);
            cmd.Parameters.AddWithValue("p", password);

            int count = Convert.ToInt32(cmd.ExecuteScalar());
            return count > 0;
        }

        public static bool Register(string login, string password)
        {
            try
            {
                using var conn = new NpgsqlConnection(connectionString);
                conn.Open();

                var cmd = new NpgsqlCommand("INSERT INTO users (login, password) VALUES (@l, @p)", conn);

                cmd.Parameters.AddWithValue("l", login);
                cmd.Parameters.AddWithValue("p", password);

                cmd.ExecuteNonQuery();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public static void SaveMessage(string from, string to, string message)
        {
            using var conn = new NpgsqlConnection(connectionString);
            conn.Open();

            var cmd = new NpgsqlCommand("INSERT INTO messages (sender, receiver, text, created_at) VALUES (@s, @r, @t, @c)", conn);

            cmd.Parameters.AddWithValue("s", from);
            cmd.Parameters.AddWithValue("r", to);
            cmd.Parameters.AddWithValue("t", message);
            cmd.Parameters.AddWithValue("c", DateTime.Now);

            cmd.ExecuteNonQuery();
        }

        public static string GetMessages(string user1, string user2)
        {
            using var conn = new NpgsqlConnection(connectionString);
            conn.Open();

            var cmd = new NpgsqlCommand(
                @"SELECT sender, text FROM messages 
                WHERE (sender=@u1 AND receiver=@u2) 
                OR (sender=@u2 AND receiver=@u1) 
                ORDER BY created_at", conn);

            cmd.Parameters.AddWithValue("u1", user1);
            cmd.Parameters.AddWithValue("u2", user2);

            using var reader = cmd.ExecuteReader();
            StringBuilder result = new StringBuilder();

            while (reader.Read())
            {
                result.Append($"{reader.GetString(0)}: {reader.GetString(1)}\n");
            }
            return result.ToString();
        }

        public static string GetAllUsers()
        {
            using var conn = new NpgsqlConnection(connectionString);
            conn.Open();

            var cmd = new NpgsqlCommand("SELECT login FROM users", conn);
            using var reader = cmd.ExecuteReader();

            List<string> users = new List<string>();
            while (reader.Read())
            {
                users.Add(reader.GetString(0));
            }
            return string.Join("|", users);
        }
    }
}

