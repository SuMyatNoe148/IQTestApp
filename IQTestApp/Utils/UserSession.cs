using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IQTestApp.Models;

namespace IQTestApp.Utils
{
    public class UserSession
    {
        public static User CurrentUser { get; set; }
        public static int currentUserQuestionIndex = 0;
        public static List<Question> UserQuestions = new List<Question>();
        public static Dictionary<int, string> UserAnswers { get; set; }

        static UserSession()
        {
            UserAnswers = new Dictionary<int, string>();
        }
        public static bool IsQuitting = false;

        public static void AddQuestions(List<Question> loadedQuestions)
        {
            UserQuestions = loadedQuestions;
        }

        /// <summary>Begins a fresh quiz: clears the quitting flag.</summary>
        public static void BeginQuiz()
        {
            IsQuitting = false;
        }

        /// <summary>
        /// Aborts a quiz in progress: flags quitting (so StartTest won't show the
        /// next question) and stops/clears the shared timer (so no result pops up).
        /// </summary>
        public static void AbortQuiz()
        {
            IsQuitting = true;
            QuizTimerManager.Instance.Reset();
        }

        public static void SaveAnswer(int questionId, string answer)
        {
            UserAnswers[questionId] = answer;
        }

        public static string GetAnswer(int questionId)
        {
            return UserAnswers.ContainsKey(questionId) ? UserAnswers[questionId] : null;
        }
    }
}
