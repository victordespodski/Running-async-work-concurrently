using System.Diagnostics;
using System.Text.Json;

namespace Exercise17
{
    class Program
    {
        static readonly SemaphoreSlim gate = new SemaphoreSlim(1, 1);
        static int visitors = 0;
        static async Task Main()
        {
            await Task.WhenAll(AddVisitorAsync(), AddVisitorAsync(), AddVisitorAsync());
            Console.WriteLine($"Visitors: {visitors}");
        }
        static async Task AddVisitorAsync()
        {
            await gate.WaitAsync();
            try
            {
                int current = visitors;
                await Task.Delay(100);
                visitors = current + 1;
            }
            finally
            {
                gate.Release();
            }
        }
    }
}

