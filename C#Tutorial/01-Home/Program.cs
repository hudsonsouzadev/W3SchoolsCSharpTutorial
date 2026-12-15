using System;

namespace Home
{
    public class Program
    {
        static void Main(string[] args)
        {

            string path = Path.Combine(AppContext.BaseDirectory, "Intro.md");

            string content = File.ReadAllText(path);

            Console.WriteLine(content);

            Console.ReadKey();
        }
    }
}