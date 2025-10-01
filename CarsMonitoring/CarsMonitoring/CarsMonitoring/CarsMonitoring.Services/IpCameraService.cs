using System;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;

namespace CarsMonitoring.Services
{
    public class IpCameraService
    {
        private readonly HttpClient _httpClient;
        private readonly string _cameraUrl;
        private readonly string _username;
        private readonly string _password;
        public IpCameraService(string cameraUrl, string username = null, string password = null)
        {
            _cameraUrl = cameraUrl;
            _username = username;
            _password = password;

            _httpClient = new HttpClient();

            // Add basic authentication if credentials provided
            if (!string.IsNullOrEmpty(username) && !string.IsNullOrEmpty(password))
            {
                var authValue = Convert.ToBase64String(
                    System.Text.Encoding.ASCII.GetBytes($"{username}:{password}"));
                _httpClient.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", authValue);
            }
        }
        public async Task<byte[]> CaptureImageAsync()
        {
                var response = await _httpClient.GetAsync(_cameraUrl);
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadAsByteArrayAsync();
        }
        public async Task SaveImageAsync(string filePath)
        {
            var imageData = await CaptureImageAsync();
            if (imageData != null)
            {
                //FileStream fsFileStream = new FileStream(filePath, FileMode.Create, FileAccess.Write);
                //await fsFileStream.WriteAsync(imageData, 0, imageData.Length);
                System.IO.File.WriteAllBytes(filePath, imageData);
                //await File.WriteAllBytesAsync(filePath, imageData);
                //Console.WriteLine($"Image saved to: {filePath}");
            }
        }
    }
}
