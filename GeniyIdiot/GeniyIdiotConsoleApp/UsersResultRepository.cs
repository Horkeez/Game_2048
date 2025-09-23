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

        public static string GetUserName()
        {
            Console.WriteLine("Напишите свое имя: ");
            var userName = Program.CheckingCorrectNameEntry();
            Console.WriteLine($"\nПриступим к игре! {userName}");
            return userName;
        }
        public static void PrintResult(Diagnose diagnose, string userName)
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
