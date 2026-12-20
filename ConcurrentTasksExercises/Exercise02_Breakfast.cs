using System.Diagnostics;
using System.Text.Json;

namespace Exercise02
{
    class Program
    {
        static async Task Main()
        {
            Stopwatch stopwatch = Stopwatch.StartNew();
            await Task.WhenAll(BoilEggsAsync(), MakeToastAsync(), MakeTeaAsync());
            stopwatch.Stop();
            Console.WriteLine($"Breakfast ready in {stopwatch.Elapsed.TotalSeconds:F1} seconds");
        }
        static async Task BoilEggsAsync()
        {
            await Task.Delay(3000);
            Console.WriteLine("Eggs are boiled");
        }
        static async Task MakeToastAsync()
        {
            await Task.Delay(2000);
            Console.WriteLine("Toast is ready");
        }
        static async Task MakeTeaAsync()
        {
            await Task.Delay(1000);
            Console.WriteLine("Tea is ready");
        }
    }
}

