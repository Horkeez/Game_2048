using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace GeniyIdiotConsoleApp
{
    public class UsersResultRepository
    {
        private static string _fileName = "UsersResults.txt";

        public static List<User> Users = new List<User>();

        public static void SaveResultToFile()
        {
            var listStrings = Users.Select(s => s.ToString()).ToList();
            using (var writer = new StreamWriter(_fileName, true, Encoding.UTF8))
            {
                listStrings.ForEach(writer.WriteLine);
            }
            Users.Clear();
        }

        public static void AddUser(User user)
        {
            Users.Add(user); 
        }

        public static void Print(List<string> strings)
        {
            
            foreach(var str in strings)
            {
                Console.WriteLine(str);
            }
        }

        public static List<string> GetDataFile()
        {
            var list = new List<string>();
            if (File.Exists(_fileName))
            {
                using (var reader = new StreamReader(_fileName, Encoding.UTF8))
                {
                    while (!reader.EndOfStream)
                    {
                        var line = reader.ReadLine();
                        list.Add(line);
                    }
                }               
            }
            return list;
        }

        public static bool WantToViewResults()
        {
            Console.Write("\nХотите посмотреть результаты предыдущих игр? ");

            return Program.GetYesNoResponse();
        }
        public static string GetUserName()
        {
            Console.WriteLine("Напишите свое имя: ");
            var userName = Program.CheckingCorrectNameEntry();
            Console.WriteLine($"\nПриступим к игре! {userName}");
            return userName;
        }

        public static void PrintResultUser(Diagnose diagnose, string userName)
        {
            Console.WriteLine("\nКоличество правильных ответов: " + diagnose.CounterCorrectAnswers);
            Console.WriteLine($"Ваш диагноз, {userName}: {diagnose}");
        }

        public static int GetValidUserResponse()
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
    }
}
