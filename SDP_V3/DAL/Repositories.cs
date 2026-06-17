using System;
using System.Data;
using MySqlConnector;
using SDP_V3.Models.Entities;

namespace SDP_V3.DAL.Repositories
{
    public static class UserRepository
    {
        public static User AuthenticateUser(string email, string password)
        {
            // Secure parameterized query to prevent SQL Injection
            string query = "SELECT * FROM Users WHERE Email = @email AND PasswordHash = @password LIMIT 1";

            MySqlParameter[] parameters = new MySqlParameter[]
            {
                new MySqlParameter("@email", email),
                new MySqlParameter("@password", password) // In a real app, this should be a hashed password!
            };

            DataTable result = DatabaseHelper.ExecuteQuery(query, parameters);

            if (result.Rows.Count == 1)
            {
                DataRow row = result.Rows[0];
                return new User
                {
                    UserID = Convert.ToInt32(row["UserID"]),
                    Email = row["Email"].ToString(),
                    Role = row["Role"].ToString(),
                    FirstName = row["FirstName"].ToString(),
                    LastName = row["LastName"].ToString()
                };
            }
            return null; // Login failed
        }
    }
}