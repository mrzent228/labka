namespace Task2
{
    using System;

    public class Program
    {
        public static int[] GenerateRandomArray(int size, int min, int max)
        {
            Random rnd = new Random();
            int[] arr = new int[size];
            for (int i = 0; i < size; i++)
                arr[i] = rnd.Next(min, max + 1);
            return arr;
        }

        public static int GetSum(int[] numbers) => numbers.Length == 0 ? 0 : numbers.Sum();
        public static double GetAverage(int[] numbers) => numbers.Length == 0 ? 0 : numbers.Average();
        public static int GetMin(int[] numbers) => numbers.Min();
        public static int GetMax(int[] numbers) => numbers.Max();

        public static void Main()
        {
            int[] arr = GenerateRandomArray(10, 1, 100);
            Console.WriteLine("Масив: " + string.Join(", ", arr));
            Console.WriteLine($"Сума = {GetSum(arr)}");
            Console.WriteLine($"Середнє = {GetAverage(arr):F2}");
            Console.WriteLine($"Мінімум = {GetMin(arr)}");
            Console.WriteLine($"Максимум = {GetMax(arr)}");
        }
    }
}