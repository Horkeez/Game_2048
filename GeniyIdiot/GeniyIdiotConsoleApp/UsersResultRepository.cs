using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace GeniyIdiotConsoleApp
{
    public class UsersResultRepository
    {
        public static string FileName { get; } = "UsersResults.txt";
        public static List<User> Users { get; set; } = new List<User>();

    }
}