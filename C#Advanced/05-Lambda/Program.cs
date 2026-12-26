using System;

namespace Lambda
{
    public class Program
    {
        static void Main(string[] args)
        {
            List<int> scores = new List<int> { 8, 15, 3, 22, 11 };
            List<int> highScores = scores.FindAll(s => s > 10);

            foreach (int score in highScores)
            {
                Console.WriteLine(score);
            }

            Console.ReadKey();
        }
    }
}