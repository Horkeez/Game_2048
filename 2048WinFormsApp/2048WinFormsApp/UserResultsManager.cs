using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;

namespace _2048WinFormsApp
{
    public static class UserResultsManager
    {
        private static readonly string filePath = "results.json";

        public static List<User> GetAll()
        {
            if (!File.Exists(filePath))
                return new List<User>();

            string json = File.ReadAllText(filePath);
            if (string.IsNullOrEmpty(json))
                return new List<User>();

            try
            {
                return JsonSerializer.Deserialize<List<User>>(json) ?? new List<User>();
            }
            catch
            {
                return new List<User>();
            }
        }

        public static void Save(User user)
        {
            List<User> results = GetAll();
            results.Add(user);

            results = results.OrderByDescending(r => r.Score).ToList();

            string json = JsonSerializer.Serialize(results);
            File.WriteAllText(filePath, json);
        }

        public static int GetBestScore()
        {
            var users = GetAll();
            if (users.Count == 0)
            {
                return 0;
            }
            return users.Max(u => u.Score);
        }
    }
}
