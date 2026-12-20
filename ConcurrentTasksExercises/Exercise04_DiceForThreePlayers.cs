using System.Diagnostics;
using System.Text.Json;

namespace Exercise04
{
    class Program
    {
        static async Task Main()
        {
            Stopwatch stopwatch = Stopwatch.StartNew();
            Task<int> first = RollDiceAsync();
            Task<int> second = RollDiceAsync();
            Task<int> third = RollDiceAsync();
            int[] rolls = await Task.WhenAll(first, second, third);
            stopwatch.Stop();
            int total = 0;
            for (int i = 0; i < rolls.Length; i++)
            {
                Console.WriteLine($"Player {i + 1}: {rolls[i]}");
                total += rolls[i];
            }
            Console.WriteLine($"Total: {total}");
            Console.WriteLine($"Took {stopwatch.Elapsed.TotalSeconds:F1} seconds");
        }
        static async Task<int> RollDiceAsync()
        {
            await Task.Delay(1000);
            return Random.Shared.Next(1, 7);
        }
    }
}

