using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace GeniyIdiotConsoleApp
{
    public class UsersResultRepository
    {
        private static string _fileName = "UsersResults.txt";
        public static List<User> Users = new List<User>();

        public static string GetUserName()
        {
            var userName = Program.CheckingCorrectNameEntry();
            return userName;
        }

        public static void AddUser(User user)
        {
            Users.Add(user);
        }

        public static void WriteToFile()
        {
            var listStrings = Users.Select(s => s.ToString()).ToList();
            using (var writer = new StreamWriter(_fileName, true, Encoding.UTF8))
            {
                listStrings.ForEach(writer.WriteLine);
            }
            Users.Clear();
        }

        public static List<string> ReadFile()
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
    }
}