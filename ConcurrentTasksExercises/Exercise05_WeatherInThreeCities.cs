using System.Diagnostics;
using System.Text.Json;

namespace Exercise05
{
    class Program
    {
        static async Task Main()
        {
            Stopwatch stopwatch = Stopwatch.StartNew();
            Task<int> sofia = GetTemperatureAsync("Sofia");
            Task<int> pernik = GetTemperatureAsync("Pernik");
            Task<int> varna = GetTemperatureAsync("Varna");
            int[] temps = await Task.WhenAll(sofia, pernik, varna);
            stopwatch.Stop();
            Console.WriteLine($"Sofia: {temps[0]}°C");
            Console.WriteLine($"Pernik: {temps[1]}°C");
            Console.WriteLine($"Varna: {temps[2]}°C");
            Console.WriteLine($"Took {stopwatch.Elapsed.TotalSeconds:F1} seconds");
        }
        static async Task<int> GetTemperatureAsync(string city)
        {
            await Task.Delay(1000);
            switch (city)
            {
                case "Sofia": return 12;
                case "Pernik": return 9;
                case "Varna": return 17;
                default: return 0;
            }
        }
    }
}

