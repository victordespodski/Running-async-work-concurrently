using System.Diagnostics;
using System.Text.Json;

namespace Exercise15
{
    class Program
    {
        static async Task Main()
        {
            Task photos = LoadAsync("photos", 1000);
            Task music = LoadAsync("music", 500);
            Task videos = LoadAsync("videos", 1500);
            try
            {
                await Task.WhenAll(photos, music, videos);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            Console.WriteLine($"photos: {(photos.IsFaulted ? "FAILED" : "OK")}");
            Console.WriteLine($"music: {(music.IsFaulted ? "FAILED" : "OK")}");
            Console.WriteLine($"videos: {(videos.IsFaulted ? "FAILED" : "OK")}");
        }
        static async Task LoadAsync(string folder, int ms)
        {
            await Task.Delay(ms);
            if (folder == "music")
                throw new Exception("music folder is corrupted");
            Console.WriteLine($"{folder} loaded");
        }
    }
}

