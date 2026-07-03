using Newtonsoft.Json;
using Partner_app.ViewModels.Common;
using Partner_app.ViewModels.Food;
using System.Data;
using System.Net.Http.Json;

namespace Partner_app.Services.Common
{
    public class ImageServices : IImageServices
    {
        public LiveUrlViewModel liveUrlViewModel = new LiveUrlViewModel();
        private readonly HttpClient _httpClient;
        public ImageServices(HttpClient httpClient)
        {
            //HttpClientHandler clientHandler = new HttpClientHandler();
            //clientHandler.ServerCertificateCustomValidationCallback += (sender, cert, chain, sslPolicyErrors) => { return true; };
            //clientHandler.SslProtocols = SslProtocols.Tls;
            //HttpClient client = new HttpClient(clientHandler);
            //_httpClient = client;

            _httpClient = httpClient;
        }
        public async Task<bool> ADDUPDATE_IMAGES_MASTER(int USER_ID, List<objImageMasterViewModels> objImageMasterViewModels)
        {

            try
            {
                string[] para = new string[2];
                para[0] = Convert.ToString(USER_ID);
                para[1] = JsonConvert.SerializeObject(objImageMasterViewModels);

                string Url = $"{liveUrlViewModel.LiveURL}/api/ImageMaster/ADDUPDATE_IMAGES_MASTER";
                var apiResponse = await _httpClient.PostAsJsonAsync(Url, para);
                if (apiResponse.IsSuccessStatusCode)
                {
                    var Content = await apiResponse.Content.ReadAsStringAsync();
                    return await Task.FromResult(Convert.ToBoolean(Content));
                }
                return false;
            }
            catch
            {
                throw;
            }
        }

        public async Task<IList<ImageMasterViewModels>> GETLIST_IMAGES_MASTER( int PROPERTY_ID)
        {
            try
            {
                string Url = $"{liveUrlViewModel.LiveURL}/api/ImageMaster/GETLIST_IMAGES_MASTER/{PROPERTY_ID}";
                HttpResponseMessage response = await _httpClient.GetAsync(Url);
                if (response.IsSuccessStatusCode)
                {
                    var Content = await response.Content.ReadAsStringAsync();
                    var info = JsonConvert.DeserializeObject<List<ImageMasterViewModels>>(Content);
                    return await Task.FromResult(info);
                }
                return null;
            }
            catch
            {
                throw;
            }
        }

        public async Task<ImageMasterViewModels> GET_IMAGES_MASTER_BYID(int PROPERTY_ID)
        {
            try

            {
                string Url = $"{liveUrlViewModel.LiveURL}/api/ImageMaster/GET_IMAGES_MASTER_BYID/{PROPERTY_ID}";
                HttpResponseMessage response = await _httpClient.GetAsync(Url);
                if (response.IsSuccessStatusCode)
                {
                    var Content = await response.Content.ReadAsStringAsync();
                    var info = JsonConvert.DeserializeObject<ImageMasterViewModels>(Content);
                    return (ImageMasterViewModels)await Task.FromResult(info);
                }
                else
                {
                    return null;
                }
            }
            catch
            {
                throw;
            }
        }

        public async Task<bool> IMAGES_MASTER_DELETE(int IMAGE_ID, int UserId)
        {
            try
            {
                string Url = $"{liveUrlViewModel.LiveURL}/api/ImageMaster/IMAGES_MASTER_DELETE/{IMAGE_ID}/{UserId}";
                HttpResponseMessage response = await _httpClient.GetAsync(Url);
                if (response.IsSuccessStatusCode)
                {
                    var Content = await response.Content.ReadAsStringAsync();
                    return Convert.ToBoolean(Content);
                }
                else
                {
                    return false;
                }
            }
            catch
            {
                throw;
            }
        }
    }
}
