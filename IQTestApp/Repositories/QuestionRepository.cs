using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IQTestApp.Data;
using IQTestApp.Models;

namespace IQTestApp.Repositories
{
    /// <summary>
    /// Concrete SQL Server implementation of <see cref="IQuestionRepository"/> (SRP, DIP).
    /// </summary>
    public class QuestionRepository : IQuestionRepository
    {
        public List<Question> GetRandomQuestions(int count)
        {
            List<Question> questions = new List<Question>();

            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();

                // Fetch random questions (MCQs, FreeText, TFs).
                // Explicit columns keep the reader stable if the table changes (DB-first).
                string query = "SELECT TOP (@Count) Id, Text, Type, Options, CorrectAnswer FROM Questions ORDER BY NEWID()";

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Count", count);

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            questions.Add(new Question
                            {
                                ID = reader.GetInt32(0),
                                Text = reader.GetString(1),
                                Type = reader.GetString(2),
                                Options = reader.IsDBNull(3) ? null : reader.GetString(3),
                                CorrectAnswer = reader.GetString(4)
                            });
                        }
                    }
                }
            }
            return questions;
        }
    }
}
