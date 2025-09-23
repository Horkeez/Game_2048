using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeniyIdiotConsoleApp
{
    public class UsersResultRepository
    {
        public readonly string FileName = "UsersResults.txt";

        public List<User> ResultsUsers = new List<User>();

        public void SaveResultToFile<T>(string filename, List<T> strings)
        {
            var listStrings = strings.Select(s => s.ToString()).ToList();
            var writer = new StreamWriter(filename, true, Encoding.UTF8);
            listStrings.ForEach(writer.WriteLine);
            writer.Close();
        }

        public List<string> GetDataFromFile(string filename)
        {
            var list = new List<string>();
            var reader = new StreamReader(filename, Encoding.UTF8);
            while (!reader.EndOfStream)
            {
                var line = reader.ReadLine();
                Console.WriteLine(line);
                list.Add(line);
            }
            reader.Close();
            return list;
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
