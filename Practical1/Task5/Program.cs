namespace Task5
{

    using System;

    public class Program
    {
        public static double GetAverage(int[] marks) => marks.Length == 0 ? 0 : marks.Average();
        public static int GetMin(int[] marks) => marks.Min();
        public static int GetMax(int[] marks) => marks.Max();

        public static void PrintGroupStatistics(int[][] groups)
        {
            for (int i = 0; i < groups.Length; i++)
            {
                Console.WriteLine(
                    $"Група {i + 1}: " +
                    $"Середній = {GetAverage(groups[i]):F2}, " +
                    $"Мінімальний = {GetMin(groups[i])}, " +
                    $"Максимальний = {GetMax(groups[i])}");
            }
        }

        public static void Main()
        {
            int[][] groups = new int[][]
            {
            new int[] { 80, 90, 70, 100, 85 },
            new int[] { 50, 60, 75, 95 },
            new int[] { 90, 92, 96, 100 }
            };

            PrintGroupStatistics(groups);
        }
    }
}
