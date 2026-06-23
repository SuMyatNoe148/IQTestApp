using IQTestApp.Models;
using System.Collections.Generic;

namespace IQTestApp.Service
{
    /// <summary>
    /// Abstraction for question business logic. Enables Dependency Inversion (SOLID-D).
    /// </summary>
    public interface IQuestionService
    {
        List<Question> GetQuestionsForTest(int questionCount);
    }
}
