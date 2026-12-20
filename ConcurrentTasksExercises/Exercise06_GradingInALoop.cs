using System.Diagnostics;
using System.Text.Json;

namespace Exercise06
{
    class Program
    {
        static async Task Main()
        {
            string[] students = { "Ana", "Boris", "Maria", "Petar", "Vlad" };
            Stopwatch stopwatch = Stopwatch.StartNew();
            List<Task<int>> tasks = new List<Task<int>>();
            foreach (string student in students)
            {
                tasks.Add(GetPointsAsync(student));
            }
            int[] points = await Task.WhenAll(tasks);
            for (int i = 0; i < students.Length; i++)
            {
                Console.WriteLine($"{students[i]}: {points[i]} points");
            }
            stopwatch.Stop();
            Console.WriteLine($"All tests checked in {stopwatch.Elapsed.TotalSeconds:F1} seconds");
        }
        static async Task<int> GetPointsAsync(string student)
        {
            await Task.Delay(1000);
            switch (student)
            {
                case "Ana": return 85;
                case "Boris": return 72;
                case "Maria": return 91;
                case "Petar": return 64;
                default: return 58;
            }
        }
    }
}

