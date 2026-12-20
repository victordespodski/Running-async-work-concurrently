using System.Diagnostics;
using System.Text.Json;

namespace Exercise18
{
    class Program
    {
        static readonly SemaphoreSlim room = new SemaphoreSlim(2);
        static async Task Main()
        {
            Stopwatch stopwatch = Stopwatch.StartNew();
            await Task.WhenAll(TryOnAsync("Ana"), TryOnAsync("Boris"), TryOnAsync("Maria"),
                TryOnAsync("Petar"), TryOnAsync("Vlad"));
            stopwatch.Stop();
            Console.WriteLine($"All done in {stopwatch.Elapsed.TotalSeconds:F1} seconds");
        }
        static async Task TryOnAsync(string name)
        {
            await room.WaitAsync();
            try
            {
                Console.WriteLine($"{name} enters the fitting room");
                await Task.Delay(1000);
                Console.WriteLine($"{name} leaves");
            }
            finally
            {
                room.Release();
            }
        }
    }
}

