using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeniyIdiotConsoleApp
{
    public class QuestionsRepository
    {
        public readonly string FileName = "Questions.txt";

        public List<Question> Questions = new List<Question>();

        public static List<Question> GetQuestions()
        {
            var questions = new List<Question>
            {
                new Question
                {
                    Description = "Сколько будет два плюс два умноженное на два?",
                    Answer = 6
                },
                new Question
                {
                    Description = "Бревно нужно распилить на 10 частей. Сколько распилов нужно сделать?",
                    Answer = 9
                },
                new Question
                {
                    Description = "На двух руках 10 пальцев. Сколько пальцев на 5 руках?",
                    Answer = 25
                },
                new Question
                {
                    Description = "Укол делают каждые полчаса. Сколько нужно минут, чтобы сделать три укола?",
                    Answer = 60
                },
                new Question
                {
                    Description = "Пять свечей горело, две потухли. Сколько свечей осталось?",
                    Answer = 2
                },
            };

            return questions;
        }
        public static List<T> RandomGeneratorQuestions<T>(List<T> questions)
        {
            var result = questions.OrderBy(x => Guid.NewGuid()).ToList();
            return result;
        }
    }
}
