using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace GeniyIdiotConsoleApp
{
    public class UsersResultRepository
    {
        private static string _fileName { get; set; } = "UsersResults.txt";
        private static List<User> _users { get; set; } = new List<User>();

        public static void AddUser(User user)
        {
            _users.Add(user);
        }

        public static void WriteToFile()
        {
            var listStrings = _users.Select(s => s.ToString()).ToList();
            using (var writer = new StreamWriter(_fileName, true, Encoding.UTF8))
            {
                listStrings.ForEach(writer.WriteLine);
            }
            _users.Clear();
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