using System.Diagnostics;
using System.Text.Json;

namespace Exercise03
{
    class Program
    {
        static async Task Main()
        {
            Stopwatch stopwatch = Stopwatch.StartNew();
            Task first = UploadAsync("photo.jpg", 1500);
            Task second = UploadAsync("video.mp4", 2000);
            await first;
            await second;
            stopwatch.Stop();
            Console.WriteLine($"Uploaded in {stopwatch.Elapsed.TotalSeconds:F1} seconds");
        }
        static async Task UploadAsync(string file, int ms)
        {
            await Task.Delay(ms);
            Console.WriteLine($"{file} uploaded");
        }
    }
}

