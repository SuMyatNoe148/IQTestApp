using IQTestApp.Models;
using IQTestApp.Repositories;
using System.Collections.Generic;

namespace IQTestApp.Service
{
    /// <summary>
    /// Implements question business logic. Depends on <see cref="IQuestionRepository"/> (DIP).
    /// </summary>
    public class QuestionService : IQuestionService
    {
        private readonly IQuestionRepository _questionRepo;

        public QuestionService(IQuestionRepository questionRepo = null)
        {
            _questionRepo = questionRepo ?? new QuestionRepository();
        }

        public List<Question> GetQuestionsForTest(int questionCount)
        {
            return _questionRepo.GetRandomQuestions(questionCount);
        }
    }
}
