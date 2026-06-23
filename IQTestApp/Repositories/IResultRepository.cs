using IQTestApp.Models;
using System;
using System.Collections.Generic;

namespace IQTestApp.Repositories
{
    /// <summary>
    /// Abstraction for result data access. Enables Dependency Inversion (SOLID-D).
    /// </summary>
    public interface IResultRepository
    {
        void AddResult(int userId, int score, string grade);
        List<TestResult> GetResultsByUser(int userId);
        DateTime? GetLatestTestTime(int userId);
        int GetTestCountToday(int userId);
    }
}
