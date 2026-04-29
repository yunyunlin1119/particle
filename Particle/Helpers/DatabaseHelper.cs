using System;
using System.Collections.Generic;
using System.Data;
//using System.Data.SqlClient;
using Microsoft.Data.SqlClient;
using Particle.Models;
namespace Particle.Helpers
{
    public static class DatabaseHelper
    {
        private static string BuildConnectionString()
        {
            var builder = new SqlConnectionStringBuilder
            {
                DataSource = string.IsNullOrWhiteSpace(GlobalData.SERVERNAME) ? "localhost" : GlobalData.SERVERNAME,
                InitialCatalog = string.IsNullOrWhiteSpace(GlobalData.DATABASENAME) ? "Particle_DB" : GlobalData.DATABASENAME,
                TrustServerCertificate = true,
                ConnectTimeout = 5
            };

            if (string.IsNullOrWhiteSpace(GlobalData.LOGINNAME))
            {
                builder.IntegratedSecurity = true;
            }
            else
            {
                builder.UserID = GlobalData.LOGINNAME;
                builder.Password = GlobalData.PASSWORD ?? string.Empty;
            }

            return builder.ConnectionString;
        }

        private static SqlConnection CreateConnection()
        {
            return new SqlConnection(BuildConnectionString());
        }

        public static bool InsertParticleData(string stkName, DateTime mTime, int pd03, int pd05, int pd10)
        {
            try
            {
                using (SqlConnection connection = CreateConnection())
                {
                    connection.Open();

                    string query = @"INSERT INTO omron_pd_rawdata (STK_NAME, m_time, pd_03, pd_05, pd_10) 
                                    VALUES (@STK_NAME, @m_time, @pd_03, @pd_05, @pd_10)";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@STK_NAME", stkName ?? "");
                        command.Parameters.AddWithValue("@m_time", mTime);
                        command.Parameters.AddWithValue("@pd_03", pd03);
                        command.Parameters.AddWithValue("@pd_05", pd05);
                        command.Parameters.AddWithValue("@pd_10", pd10);

                        command.ExecuteNonQuery();
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Log($"Database error: {ex.Message}");
                return false;
            }
        }

        public static bool TestConnection()
        {
            try
            {
                using (SqlConnection connection = CreateConnection())
                {
                    connection.Open();
                    return true;
                }
            }
            catch (Exception ex)
            {
                Logger.Log($"Database connection failed: {ex.Message}");
                return false;
            }
        }

        public static DataTable QueryParticleData(string stkName, DateTime startTime, DateTime endTime)
        {
            try
            {
                using (SqlConnection connection = CreateConnection())
                {
                    connection.Open();

                    string query = @"SELECT STK_NAME, m_time, pd_03, pd_05, pd_10 
                                    FROM omron_pd_rawdata 
                                    WHERE (STK_NAME = @STK_NAME OR @STK_NAME = '')
                                    AND m_time >= @StartTime 
                                    AND m_time <= @EndTime
                                    ORDER BY m_time ASC";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@STK_NAME", stkName ?? "");
                        command.Parameters.AddWithValue("@StartTime", startTime);
                        command.Parameters.AddWithValue("@EndTime", endTime);

                        SqlDataAdapter adapter = new SqlDataAdapter(command);
                        DataTable dataTable = new DataTable();
                        adapter.Fill(dataTable);
                        return dataTable;
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Log($"Database query error: {ex.Message}");
                return new DataTable();
            }
        }

        public static List<(DateTime Time, int Value03, int Value05, int Value10)> QueryParticleDataAsList(string stkName, DateTime startTime, DateTime endTime)
        {
            var result = new List<(DateTime, int, int, int)>();
            try
            {
                DataTable dt = QueryParticleData(stkName, startTime, endTime);
                foreach (DataRow row in dt.Rows)
                {
                    var time = (DateTime)row["m_time"];
                    var val03 = (int)row["pd_03"];
                    var val05 = (int)row["pd_05"];
                    var val10 = (int)row["pd_10"];
                    result.Add((time, val03, val05, val10));
                }
            }
            catch (Exception ex)
            {
                Logger.Log($"QueryParticleDataAsList error: {ex.Message}");
            }
            return result;
        }

        public static List<string> GetStockerList()
        {
            var result = new List<string>();
            try
            {
                using (SqlConnection connection = CreateConnection())
                {
                    connection.Open();

                    string query = @"SELECT DISTINCT STK_NAME FROM omron_pd_rawdata ORDER BY STK_NAME";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string stkName = reader["STK_NAME"].ToString() ?? "";
                                if (!string.IsNullOrWhiteSpace(stkName))
                                {
                                    result.Add(stkName);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Log($"GetStockerList error: {ex.Message}");
            }
            return result;
        }
    }
}
