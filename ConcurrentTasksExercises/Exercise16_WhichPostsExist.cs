using System.Diagnostics;
using System.Text.Json;

namespace Exercise16
{
    class Program
    {
        static async Task Main()
        {
            int[] ids = { 1, 50, 100, 101, 500 };
            using HttpClient client = new HttpClient();
            List<Task<HttpResponseMessage>> tasks = new List<Task<HttpResponseMessage>>();
            foreach (int id in ids)
            {
                tasks.Add(client.GetAsync("https://jsonplaceholder.typicode.com/posts/" + id));
            }
            HttpResponseMessage[] responses;
            try
            {
                responses = await Task.WhenAll(tasks);
            }
            catch
            {
                // WhenAll has finished every request; release any successful responses too.
                foreach (Task<HttpResponseMessage> task in tasks)
                    if (task.IsCompletedSuccessfully)
                        (await task).Dispose();
                throw;
            }
            try
            {
                int count = 0;
                for (int i = 0; i < ids.Length; i++)
                {
                    Console.WriteLine($"Post {ids[i]}: {(int)responses[i].StatusCode}");
                    if (responses[i].IsSuccessStatusCode)
                        count++;
                }
                Console.WriteLine($"Found {count} of 5 posts.");
            }
            finally
            {
                foreach (HttpResponseMessage response in responses)
                    response.Dispose();
            }
        }
    }
}

