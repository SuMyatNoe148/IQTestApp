using IQTestApp.Models;
using System.Collections.Generic;

namespace IQTestApp.Service
{
    /// <summary>
    /// Abstraction for result business logic. Enables Dependency Inversion (SOLID-D).
    /// </summary>
    public interface IResultService
    {
        int CalculateScore();
        string DetermineGrade(int score, int totalQuestions);
        int CalculateIQScore(int rawScore, int totalQuestions);
        void InsertResult(int userId, int score, string grade);
        List<TestResult> GetResultsForCurrentUser();
        string CanStartTest(int userId);
    }
}
