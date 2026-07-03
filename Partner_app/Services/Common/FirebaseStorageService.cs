using Microsoft.AspNetCore.Components.Forms;
using Partner_app.ViewModels.Food;
using System.Net.Http.Headers;

namespace Partner_app.Services.Common
{
    public class FirebaseStorageService : IFirebaseStorageService
    {

        public LiveUrlViewModel liveUrlViewModel = new LiveUrlViewModel();
        private readonly HttpClient _httpClient;
        public FirebaseStorageService(HttpClient httpClient)
        {
            //HttpClientHandler clientHandler = new HttpClientHandler();
            //clientHandler.ServerCertificateCustomValidationCallback += (sender, cert, chain, sslPolicyErrors) => { return true; };
            //clientHandler.SslProtocols = SslProtocols.Tls;
            //HttpClient client = new HttpClient(clientHandler);
            //_httpClient = client;

            _httpClient = httpClient;
        }

        public async Task<string> UploadImageAsync(IBrowserFile file)
        {
            try
            {
                var content = new MultipartFormDataContent();

                var stream = file.OpenReadStream(5 * 1024 * 1024); // 5MB
                var fileContent = new StreamContent(stream);
                fileContent.Headers.ContentType =
                    new MediaTypeHeaderValue(file.ContentType);

                content.Add(fileContent, "file", file.Name);

                string Url = $"{liveUrlViewModel.LiveURL}/api/FirebaseStorage/upload-image";

                HttpResponseMessage response =
                    await _httpClient.PostAsync(Url, content);

                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadAsStringAsync();
                }

                return null;
            }
            catch
            {
                throw;
            }
        }
    }
}
