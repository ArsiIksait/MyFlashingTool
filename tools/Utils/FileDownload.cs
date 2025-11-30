using System.IO;
using System.Net.Http;

namespace tools.Utils
{
    class FileDownload
    {
        private static readonly HttpClient HttpClient = new();

        public static async Task<bool> DownloadAsync(string url, string folderPath, string fileName)
        {
            var uri = new Uri(url);

            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            var filePath = Path.Combine(folderPath, fileName);

            if (File.Exists(filePath))
                return true;

            using var response = await HttpClient.GetAsync(uri);

            if (response.IsSuccessStatusCode)
            {
                using var fs = File.Create(filePath);
                using var stream = await response.Content.ReadAsStreamAsync();
                await stream.CopyToAsync(fs);
                
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
