using System;
using System.Data;
using MySqlConnector;

namespace SDP_V3.DAL
{
    public static class DatabaseHelper
    {
        // TODO: Replace this with your actual MySQL Workbench credentials later!
        private static readonly string ConnectionString = "Server=localhost;Database=PLF_System;Uid=root;Pwd=YourPassword;";

        /// <summary>
        /// Executes a SELECT query and returns the results in a DataTable.
        /// </summary>
        public static DataTable ExecuteQuery(string query, MySqlParameter[] parameters = null)
        {
            DataTable dataTable = new DataTable();

            using (MySqlConnection conn = new MySqlConnection(ConnectionString))
            {
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    // Add parameters if any exist (This prevents SQL Injection!)
                    if (parameters != null)
                    {
                        cmd.Parameters.AddRange(parameters);
                    }

                    try
                    {
                        conn.Open();
                        using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                        {
                            adapter.Fill(dataTable);
                        }
                    }
                    catch (Exception ex)
                    {
                        // In a real production app, we would log this error to a file
                        throw new Exception("Database Query Error: " + ex.Message);
                    }
                }
            }
            return dataTable;
        }

        /// <summary>
        /// Executes INSERT, UPDATE, or DELETE queries and returns the number of rows affected.
        /// </summary>
        public static int ExecuteNonQuery(string query, MySqlParameter[] parameters = null)
        {
            int affectedRows = 0;

            using (MySqlConnection conn = new MySqlConnection(ConnectionString))
            {
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    if (parameters != null)
                    {
                        cmd.Parameters.AddRange(parameters);
                    }

                    try
                    {
                        conn.Open();
                        affectedRows = cmd.ExecuteNonQuery();
                    }
                    catch (Exception ex)
                    {
                        throw new Exception("Database Execution Error: " + ex.Message);
                    }
                }
            }
            return affectedRows;
        }
    }
}