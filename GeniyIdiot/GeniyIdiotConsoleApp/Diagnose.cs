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

                if (percentage < 20 ) return "Кретин";
                if (percentage < 40) return "Идиот";
                if (percentage < 60) return "Дурак";
                if (percentage < 75) return "Нормальный";
                if (percentage <= 90) return "Талант";
                return "Гений";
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
