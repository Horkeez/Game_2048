using System;
using System.Linq;
using System.Collections.Generic;
using System.IO;

namespace GeniyIdiotConsoleApp
{
    class Program
    {
        private static void Main()
        {
            var flagGame = true;
            while (flagGame)
            {
                var userName = GetUserName();
                var questions = RandomGenerator(GetQuestions());
                var countQuestions = questions.Count;
                var diagnose = new Diagnose(countQuestions);
                var currentNumberQuestion = 1;
                var usersResultRep = new UsersResultRepository();
                var questionsRep = new QuestionsRepository();
                var fileManager = new FileManager();

                questions.ForEach(question => questionsRep.Questions.Add(question.ToString()));

                questions.ForEach(question =>
                {
                    Console.WriteLine($"\nВопрос {currentNumberQuestion}: {question.Description}");
                    var userAnswer = GetValidUserResponse();

                    if (userAnswer == question.Answer)
                    {
                        diagnose.CounterCorrectAnswers++;
                    }

                    currentNumberQuestion++;
                });

                PrintResult(diagnose, userName);

                var user = new User(userName, diagnose);

                usersResultRep.ResultsUsers.Add(user.ToString());

                fileManager.SaveFile(usersResultRep._fileName, usersResultRep.ResultsUsers);

                if (!File.Exists(questionsRep._fileName))
                {
                    fileManager.SaveFile(questionsRep._fileName, questionsRep.Questions);
                }

                if (WantToViewResults())
                {
                    PrintHeaderGames();
                    fileManager.GetDataFile(usersResultRep._fileName);
                }

                flagGame = WantToPlayAgain();
            }
            Console.WriteLine("\nИгра окончена");
        }

        private static void PrintHeaderGames()
        {
            Console.WriteLine("_______________________________Результаты предыдущих игр_______________________________");
            Console.WriteLine();
        }

        private static int GetValidUserResponse()
        {
            while (true)
            {
                var userInput = Console.ReadLine();

                try
                {
                    return Convert.ToInt32(userInput);
                }
                catch (FormatException)
                {
                    Console.WriteLine("\nВы ввели не числовое значение, попробуйте еще раз");
                }
                catch (OverflowException)
                {
                    Console.WriteLine("\nВведенное число слишком большое, попробуйте еще раз");
                }
            }
        }

        private static bool WantToPlayAgain()
        {
            Console.Write("\nХотите сыграть еще раз? ");

            return GetYesNoResponse();
        }
        private static bool WantToViewResults()
        {
            Console.Write("\nХотите посмотреть результаты предыдущих игр? ");

            return GetYesNoResponse();
        }
        private static bool GetYesNoResponse()
        {
            Console.WriteLine("Напишите 'ДА' или 'НЕТ':");
            while (true)
            {
                var answerUser = Console.ReadLine().ToLower().Trim();

                switch (answerUser)
                {
                    case "да":
                        return true;
                    case "нет":
                        return false;
                    default:
                        Console.WriteLine("Некорректный ввод. Пожалуйста, введите 'ДА' или 'НЕТ'.");
                        break;
                }
            }
        }

        private static void PrintResult(Diagnose diagnose, string userName)
        {
            Console.WriteLine("\nКоличество правильных ответов: " + diagnose.CounterCorrectAnswers);
            Console.WriteLine($"Ваш диагноз, {userName}: {diagnose}");
        }

        private static string GetUserName()
        {
            Console.WriteLine("Напишите свое имя: ");
            var userName = CheckingCorrectNameEntry();
            Console.WriteLine($"\nПриступим к игре! {userName}");
            return userName;
        }

        private static string CheckingCorrectNameEntry()
        {
            var inputString = Console.ReadLine();
            var flagInputString = string.IsNullOrWhiteSpace(inputString);
            while (true)
            {
                if (!flagInputString)
                {
                    return inputString;
                }
                else
                {
                    Console.WriteLine("Ошибка ввода(поле не может быть пустым!)\nПовторите попытку: ");
                    inputString = Console.ReadLine();
                    flagInputString = string.IsNullOrWhiteSpace(inputString);
                }
            }
        }

        private static List<Question> GetQuestions()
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

        private static List<T> RandomGenerator<T>(List<T> questions)
        {
            var result = questions.OrderBy(x => Guid.NewGuid()).ToList();
            return result;
        }
    }
}