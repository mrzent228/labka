namespace Task1
{
    using System;

    public class Program
    {
        public static bool IsEven(int number)
        {
            return number % 2 == 0;
        }

        public static string GetMessage(int number)
        {
            return IsEven(number) ? "Двері відкриваються!" : "Двері зачинені...";
        }

        public static void Main()
        {
            Console.Write("Введіть число: ");
            int num = int.Parse(Console.ReadLine());
            Console.WriteLine(GetMessage(num));
        }
    }
}