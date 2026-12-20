using System.Diagnostics;
using System.Text.Json;

namespace Exercise08
{
    class Program
    {
        static async Task Main()
        {
            // Use the executable directory even when launched from the repository root.
            string monday = Path.Combine(AppContext.BaseDirectory, "monday.txt");
            string tuesday = Path.Combine(AppContext.BaseDirectory, "tuesday.txt");
            string wednesday = Path.Combine(AppContext.BaseDirectory, "wednesday.txt");
            await Task.WhenAll(
                File.WriteAllTextAsync(monday, "Math, Programming"),
                File.WriteAllTextAsync(tuesday, "English, History"),
                File.WriteAllTextAsync(wednesday, "PE, Physics"));
            Console.WriteLine("3 files saved.");
            string[] days = await Task.WhenAll(
                File.ReadAllTextAsync(monday),
                File.ReadAllTextAsync(tuesday),
                File.ReadAllTextAsync(wednesday));
            Console.WriteLine($"Monday: {days[0]}");
            Console.WriteLine($"Tuesday: {days[1]}");
            Console.WriteLine($"Wednesday: {days[2]}");
        }
    }
}

