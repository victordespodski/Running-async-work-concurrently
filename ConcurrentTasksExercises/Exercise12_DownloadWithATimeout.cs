using System.Diagnostics;
using System.Text.Json;

namespace Exercise12
{
    class Program
    {
        static async Task Main()
        {
            Console.Write("Timeout (ms): ");
            int ms = int.Parse(Console.ReadLine()!);
            using HttpClient client = new HttpClient();
            using CancellationTokenSource cancellation = new CancellationTokenSource();
            Task<string> download = client.GetStringAsync(
                "https://jsonplaceholder.typicode.com/photos", cancellation.Token);
            Task timeout = Task.Delay(ms);
            Task finished = await Task.WhenAny(download, timeout);
            if (finished == timeout)
            {
                Console.WriteLine($"Timeout! No answer in {ms} ms.");
                // Observe the losing request so cancellation or network failures are not lost.
                cancellation.Cancel();
                try { await download; }
                catch (OperationCanceledException) { }
                catch (HttpRequestException) { }
            }
            else
            {
                await download;
                Console.WriteLine("Download finished in time.");
            }
        }
    }
}

