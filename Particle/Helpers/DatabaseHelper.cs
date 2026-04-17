using System;
//using System.Data.SqlClient;
using Microsoft.Data.SqlClient;
using Particle.Models;
namespace Particle.Helpers
{
    public static class DatabaseHelper
    {
        private static readonly string ConnectionString =
            //@"Server=localhost;Database=Particle_DB;User Id=sa;Password=ada0429!;TrustServerCertificate=True;";
            $@"Server={GlobalData.SERVERNAME};Database={GlobalData.DATABASENAME};User Id={GlobalData.LOGINNAME};Password={GlobalData.PASSWORD};TrustServerCertificate=True;";

        public static bool InsertParticleData(string stkName, DateTime mTime, int pd03, int pd05, int pd10)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(ConnectionString))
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
                using (SqlConnection connection = new SqlConnection(ConnectionString))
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
    }
}