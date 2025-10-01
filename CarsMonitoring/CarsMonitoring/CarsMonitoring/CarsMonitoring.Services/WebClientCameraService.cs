using System.Net;
using Utilities;

namespace CarsMonitoring.Services
{
    public class WebClientCameraService
    {
        public static void CaptureImage(string cameraUrl, string savePath, string username = null, string password = null)
        {
            using (WebClient client = new WebClient())
            {
                // Add credentials if provided
                if (!string.IsNullOrEmpty(username) && !string.IsNullOrEmpty(password))
                {
                    client.Credentials = new NetworkCredential(username, password);
                }

                try
                {
                    client.DownloadFile(cameraUrl, savePath);
                    //Console.WriteLine($"Image saved to: {savePath}");
                }
                catch (WebException ex)
                {
                    ErrorHandler.LogErrorSilently(ex);
                }
            }
        }
    }
}
