using IQTestApp.Models;
using System.Collections.Generic;

namespace IQTestApp.Repositories
{
    /// <summary>
    /// Abstraction for question data access. Enables Dependency Inversion (SOLID-D).
    /// </summary>
    public interface IQuestionRepository
    {
        List<Question> GetRandomQuestions(int count);
    }
}
