using IQTestApp.Models;
using IQTestApp.Repositories;
using IQTestApp.Utils;
using System;
using System.Collections.Generic;
using System.Linq;

namespace IQTestApp.Service
{
    /// <summary>
    /// Implements result business logic. Depends on <see cref="IResultRepository"/> (DIP).
    /// </summary>
    public class ResultService : IResultService
    {
        private readonly IResultRepository _resultRepo;

        public ResultService(IResultRepository resultRepo = null)
        {
            _resultRepo = resultRepo ?? new ResultRepository();
        }

        /// <summary>Counts the number of correctly answered questions in the current session.</summary>
        public int CalculateScore()
        {
            int correctAnswers = 0;

            // Access UserAnswers to check the user's answers
            foreach (var questionAnswerPair in UserSession.UserAnswers)
            {
                int questionId = questionAnswerPair.Key;
                string userAnswer = questionAnswerPair.Value;
                // Find the corresponding question in the UserQuestions list
                Question question = UserSession.UserQuestions.FirstOrDefault(q => q.ID == questionId);

                if (question != null)
                {
                    // Check if the answer is correct
                    if (IsAnswerCorrect(question, userAnswer))
                    {
                        correctAnswers++;
                    }
                }
                else
                {
                    Console.WriteLine(string.Format("Warning: Question with ID {0} not found.", questionId));
                }

            }
            return correctAnswers;
        }

        private bool IsAnswerCorrect(Question question, string userAnswer)
        {
            // Compare the user's answer with the correct answer from the Question object
            return string.Equals(userAnswer, question.CorrectAnswer, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Determines the letter grade based on raw score and total question count.
        /// </summary>
        public string DetermineGrade(int score, int totalQuestions)
        {
            if (totalQuestions == 20)
            {
                if (score > 15) return "A";
                if (score >= 11) return "B";
                if (score >= 6)  return "C";
                return "D";
            }
            else if (totalQuestions == 40)
            {
                if (score > 30) return "A";
                if (score >= 21) return "B";
                if (score >= 11) return "C";
                return "D";
            }
            return "D";
        }

        /// <summary>
        /// Maps a raw score and total question count to an estimated IQ number (70–145 range).
        /// </summary>
        public int CalculateIQScore(int rawScore, int totalQuestions)
        {
            double percentage = totalQuestions > 0 ? (double)rawScore / totalQuestions : 0;
            // IQ scale: 70 (0%) to 145 (100%), mean ~100 at 50%
            int iq = (int)Math.Round(70 + percentage * 75);
            return Math.Max(70, Math.Min(145, iq));
        }

        /// <summary>Persists the test result to the database.</summary>
        public void InsertResult(int userId, int score, string grade)
        {
            _resultRepo.AddResult(userId, score, grade);
        }

        /// <summary>Returns all results for the currently logged-in user.</summary>
        public List<TestResult> GetResultsForCurrentUser()
        {
            return _resultRepo.GetResultsByUser(UserSession.CurrentUser.ID);
        }

        public const int CooldownHours = 1;
        public const int MaxTestsPerDay = 3;

        /// <summary>
        /// Returns null if the user can start a test, or an error message string if blocked.
        /// </summary>
        /// <summary>
        /// Checks cooldown and daily limit rules. Returns null if allowed, or an error message if blocked.
        /// </summary>
        public string CanStartTest(int userId)
        {
            int todayCount = _resultRepo.GetTestCountToday(userId);
            if (todayCount >= MaxTestsPerDay)
                return string.Format("You have reached the daily limit of {0} tests. Please come back tomorrow!", MaxTestsPerDay);

            DateTime? lastTest = _resultRepo.GetLatestTestTime(userId);
            if (lastTest.HasValue)
            {
                double minutesSince = (DateTime.Now - lastTest.Value).TotalMinutes;
                double cooldownMinutes = CooldownHours * 60;
                if (minutesSince < cooldownMinutes)
                {
                    int remaining = (int)Math.Ceiling(cooldownMinutes - minutesSince);
                    return string.Format("Please wait {0} more minute(s) before starting a new test (1-hour cooldown).", remaining);
                }
            }
            return null;
        }
    }
}
