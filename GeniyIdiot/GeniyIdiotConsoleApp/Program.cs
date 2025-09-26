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
            QuestionsRepository.Initialize();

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
            FileManager.Write(UsersResultRepository.FileName, UsersResultRepository.Users, true);

            if (GetYesNoResponse("Хотите посмотреть результаты предыдущих игр?"))
            {
                PrintHeaderGames();
                var results = FileManager.Read(UsersResultRepository.FileName);
                PrintLines(results);
            }

            if (GetYesNoResponse("Хотите добавить новый вопрос в программу?"))
            {
                Console.WriteLine("Напишите вопрос:");
                var description = GetСorrectStringValue();
                Console.WriteLine("Напишите ответ:");
                var answer = GetValidUserResponse();

                QuestionsRepository.Add(description, answer);

                Console.WriteLine("Вопрос добавлен!");
            }
            if (GetYesNoResponse("Хотите удалить вопрос из программы?"))
            {
                QuestionsRepository.Initialize();

                var listQuestions = QuestionsRepository.GetAll();
                Console.WriteLine("Список вопросов:");
                PrintLines(listQuestions);
                Console.Write("Введите номер вопроса, который хотите удалить: ");
                int numberQuestion;

                while (true)
                {
                    numberQuestion = GetValidUserResponse();
                    if (numberQuestion > 0 && numberQuestion <= listQuestions.Count)
                    {
                        break;
                    }
                    Console.WriteLine("Введите существующий номер вопроса!");
                }
                QuestionsRepository.DeleteByIndex(numberQuestion - 1);

                Console.WriteLine("Вопрос успешно удалён!!");
            }

            return GetYesNoResponse("Хотите сыграть еще раз?");
        }

        private static void PrintLines<T>(List<T> list)
        {
            for(int i = 0; i < list.Count; i++)
            {
                Console.WriteLine($"{i + 1}) {list[i]}");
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

        private static string GetUserName()
        {
            var userName = GetСorrectStringValue();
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

        private static bool GetYesNoResponse(string str)
        {
            Console.WriteLine($"\n{str}");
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

        public static string GetСorrectStringValue()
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