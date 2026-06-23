using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using IQTestApp.Data;
using IQTestApp.Models;

namespace IQTestApp.Repositories
{
    /// <summary>
    /// Concrete SQL Server implementation of <see cref="IResultRepository"/> (SRP, DIP).
    /// </summary>
    public class ResultRepository : IResultRepository
    {
        public void AddResult(int userId, int score, string grade)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                const string sql = "INSERT INTO Results (user_id, score, grade, date_time) VALUES (@userId, @score, @grade, @dateTime)";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@userId",   userId);
                    cmd.Parameters.AddWithValue("@score",    score);
                    cmd.Parameters.AddWithValue("@grade",    grade);
                    cmd.Parameters.AddWithValue("@dateTime", DateTime.Now);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public List<TestResult> GetResultsByUser(int userId)
        {
            var results = new List<TestResult>();
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                const string sql = "SELECT Id, user_id, score, grade, date_time FROM Results WHERE user_id = @userId ORDER BY date_time DESC";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@userId", userId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                            results.Add(new TestResult(
                                reader.GetInt32(0),
                                reader.GetInt32(1),
                                reader.GetInt32(2),
                                reader.GetString(3),
                                reader.GetDateTime(4)
                            ));
                    }
                }
            }
            return results;
        }

        public DateTime? GetLatestTestTime(int userId)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                const string sql = "SELECT TOP 1 date_time FROM Results WHERE user_id = @userId ORDER BY date_time DESC";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@userId", userId);
                    object val = cmd.ExecuteScalar();
                    return val != null ? (DateTime?)Convert.ToDateTime(val) : null;
                }
            }
        }

        public int GetTestCountToday(int userId)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                const string sql = "SELECT COUNT(*) FROM Results WHERE user_id = @userId AND CAST(date_time AS DATE) = CAST(GETDATE() AS DATE)";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@userId", userId);
                    return (int)cmd.ExecuteScalar();
                }
            }
        }
    }
}
