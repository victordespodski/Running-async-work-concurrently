using System.Diagnostics;
using System.Text.Json;

namespace Exercise10
{
    class Program
    {
        static async Task Main()
        {
            Task<string> bus = ArriveAsync("Bus 12", 2000);
            Task<string> tram = ArriveAsync("Tram 5", 1000);
            Task<string> finished = await Task.WhenAny(bus, tram);
            string first = await finished;
            Console.WriteLine($"Get on the {first}!");
        }
        static async Task<string> ArriveAsync(string vehicle, int ms)
        {
            await Task.Delay(ms);
            return vehicle;
        }
    }
}

