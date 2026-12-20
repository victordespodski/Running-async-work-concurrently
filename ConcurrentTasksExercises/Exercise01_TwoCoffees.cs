using System.Diagnostics;
using System.Text.Json;

namespace Exercise01
{
    class Program
    {
        static async Task Main()
        {
            Stopwatch stopwatch = Stopwatch.StartNew();
            Task espresso = MakeCoffeeAsync("Espresso", 2000);
            Task latte = MakeCoffeeAsync("Latte", 3000);
            await Task.WhenAll(espresso, latte);
            stopwatch.Stop();
            Console.WriteLine($"Both coffees ready in {stopwatch.Elapsed.TotalSeconds:F1} seconds");
        }
        static async Task MakeCoffeeAsync(string name, int ms)
        {
            Console.WriteLine($"Making {name}...");
            await Task.Delay(ms);
            Console.WriteLine($"{name} is ready");
        }
    }
}

