using System;
using System.Collections.Generic;
using System.Linq;

namespace GeniyIdiotConsoleApp
{
    class Program
    {
        private static void Main()
        {
            while (PlayOneGame()) { }

            Console.WriteLine("\nИгра окончена");
        }

        private static bool PlayOneGame()
        {
            var questions = QuestionsRepository.GetMixedQuestions();
            var countQuestions = questions.Count;
            var diagnose = new Diagnose(countQuestions);
            var currentNumberQuestion = 1;

            Console.WriteLine("Напишите свое имя: ");
            var userName = GetUserName();
            Console.WriteLine($"\nПриступим к игре! {userName}");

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

            PrintResultUser(diagnose, userName);
            UsersResultRepository.Users.Add(new User(userName, diagnose));
            FileManager.Write(UsersResultRepository.FileName, UsersResultRepository.Users);

            if (WantToViewResults())
            {
                PrintHeaderGames();
                var results = FileManager.Read(UsersResultRepository.FileName);
                PrintResults(results);
            }

            return WantToPlayAgain();
        }

        private static void PrintResults(List<string> strings)
        {
            foreach (var str in strings)
            {
                Console.WriteLine(str);
            }
        }

        private static void PrintResultUser(Diagnose diagnose, string userName)
        {
            Console.WriteLine("\nКоличество правильных ответов: " + diagnose.CounterCorrectAnswers);
            Console.WriteLine($"Ваш диагноз, {userName}: {diagnose}");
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

        private static bool WantToViewResults()
        {
            Console.Write("\nХотите посмотреть результаты предыдущих игр? ");
            return GetYesNoResponse();
        }

        private static string GetUserName()
        {
            var userName = CheckingCorrectNameEntry();
            return userName;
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

        public static List<Question> GetMixedQuestions()
        {
            var result = QuestionsRepository.Questions.OrderBy(x => Guid.NewGuid()).ToList();
            return result;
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