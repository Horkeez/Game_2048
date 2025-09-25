using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

namespace GeniyIdiotConsoleApp
{
    public class QuestionsRepository
    {
        public static string FileName { get; set; } = "Question.txt";

        public static List<Question> Questions { get; set; } = new List<Question>()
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

        public static void LoadQuestions()
        {
            if (File.Exists(FileName))
            { 
                var lines = FileManager.Read(FileName);
                Questions.Clear();

                foreach(var line in lines)
                {
                    var parts = line.Split('#');
                    if (parts.Length == 2 && int.TryParse(parts[1], out int answer))
                    {
                        Questions.Add(new Question { Description = parts[0], Answer = answer });
                    }
                        
                }
            }    
        }

        public static void SaveQuestions()
        {
            FileManager.Write(FileName, Questions, false);
        }

        public static List<Question> GetMixedQuestions()
        {
            var result = Questions.OrderBy(x => Guid.NewGuid()).ToList();
            return result;
        }

        public static void Delete()
        {

        }
    }
}