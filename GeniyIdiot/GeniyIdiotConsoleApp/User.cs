using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeniyIdiotConsoleApp
{
    public class User
    {
        public string FullName { get; set; }
        public Diagnose Diagnose { get; set; }
        
        public User(string fullName, Diagnose diagnose)
        {
            FullName = fullName;
            Diagnose = diagnose;
        }
        public override string ToString()
        {
            return $"{FullName}: кол-во правильных ответов - {Diagnose.CounterCorrectAnswers} | ДИАГНОЗ - {Diagnose}";
        }  

    }
}
