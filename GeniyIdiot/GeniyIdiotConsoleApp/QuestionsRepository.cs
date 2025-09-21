using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeniyIdiotConsoleApp
{
    public class QuestionsRepository
    {
        public readonly string _fileName = "Questions.txt";
        public List<string> Questions = new List<string>();
    }
}
