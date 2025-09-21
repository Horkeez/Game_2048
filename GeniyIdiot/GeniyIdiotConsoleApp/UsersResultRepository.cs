using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeniyIdiotConsoleApp
{
    public class UsersResultRepository
    {
        private readonly string _fileName = "UsersResults.txt";    
        public List<string> ResultsUsers { get; set; }
    }
}
