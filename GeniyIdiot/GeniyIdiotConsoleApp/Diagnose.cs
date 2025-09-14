namespace GeniyIdiotConsoleApp
{
    public class Diagnose(int countQuestions)
    {
        public int CounterCurrectAnswers { get; set; }
        public string Description
        {
            get
            {
                int percentage = GetCorrectAnswersPercentage();

                if (percentage <= 20 ) return "Вы кретин :)";
                if (percentage <= 40) return "Вы идиот :)";
                if (percentage <= 60) return "Вы Дурак !";
                if (percentage <= 75) return "Вы нормальный человек :)";
                if (percentage <= 9) return "Вы талант :)";
                return "Вы ГЕНИЙ !!!";
            }
        }
        public override string ToString()
        {
            return $"{Description}";
        }

        public int GetCorrectAnswersPercentage()
        {
            double percentage = (double)CounterCurrectAnswers / countQuestions * 100;
            int resultRounding = (int)Math.Round(percentage);
            return resultRounding;
        }
    }
}
