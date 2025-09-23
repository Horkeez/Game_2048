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
                var userName = UsersResultRepository.GetUserName();
                var questions = QuestionsRepository.RandomGeneratorQuestions(QuestionsRepository.GetQuestions());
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

                UsersResultRepository.PrintResult(diagnose, userName);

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

        private static bool WantToPlayAgain()
        {
            Console.Write("\nХотите сыграть еще раз? ");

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

        public static string CheckingCorrectNameEntry()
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

        private static List<T> RandomGeneratorQuestions<T>(List<T> questions)
        {
            var result = questions.OrderBy(x => Guid.NewGuid()).ToList();
            return result;
        }
    }
}