using System;

namespace IQTestApp.Models
{
    /// <summary>
    /// Represents a single test result. Maps directly to the Results DB table.
    /// </summary>
    public class TestResult
    {
        public int ID { get; set; }
        public int UserId { get; set; }
        public int Score { get; set; }
        public string Grade { get; set; }
        public DateTime DateTime { get; set; }

        public TestResult(int id, int userId, int score, string grade, DateTime dateTime)
        {
            ID       = id;
            UserId   = userId;
            Score    = score;
            Grade    = grade;
            DateTime = dateTime;
        }
    }
}
