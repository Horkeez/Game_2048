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
                var userResultRep = new UsersResultRepository();
                var userName = UsersResultRepository.GetUserName();
                var questions = QuestionsRepository.RandomGeneratorQuestions(QuestionsRepository.GetAll());
                var countQuestions = questions.Count;
                var diagnose = new Diagnose(countQuestions);
                var currentNumberQuestion = 1;
                var users = new List<User>();

                questions.ForEach(question =>
                {
                    Console.WriteLine($"\nВопрос {currentNumberQuestion}: {question.Description}");
                    var userAnswer = UsersResultRepository.GetValidUserResponse();

                    if (userAnswer == question.Answer)
                    {
                        diagnose.CounterCorrectAnswers++;
                    }

                    currentNumberQuestion++;
                });

                UsersResultRepository.PrintResultUser(diagnose, userName);

                var user = new User(userName, diagnose);

                userResultRep.Users.Add(user);

                userResultRep.SaveResultToFile();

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
    }
}