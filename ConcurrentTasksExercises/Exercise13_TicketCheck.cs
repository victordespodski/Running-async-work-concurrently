using System.Diagnostics;
using System.Text.Json;

namespace Exercise13
{
    class Program
    {
        static async Task Main()
        {
            Console.Write("Ticket number: ");
            int number = int.Parse(Console.ReadLine()!);
            try
            {
                Console.WriteLine(await CheckTicketAsync(number));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            Console.WriteLine("Next, please!");
        }
        static async Task<string> CheckTicketAsync(int number)
        {
            await Task.Delay(500);
            if (number <= 0)
                throw new ArgumentException("Invalid ticket number");
            return $"Ticket {number} is valid";
        }
    }
}

