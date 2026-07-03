using Newtonsoft.Json;
using Partner_app.ViewModels.Food;
using Partner_app.ViewModels.Stay;
using System.Net.Http.Json;

namespace Partner_app.Services.StayIn
{
    public class ShareTypeServices : IShareTypeServices
    {
        public LiveUrlViewModel liveUrlViewModel = new LiveUrlViewModel();
        private readonly HttpClient _httpClient;
        public ShareTypeServices(HttpClient httpClient)
        {
            //HttpClientHandler clientHandler = new HttpClientHandler();
            //clientHandler.ServerCertificateCustomValidationCallback += (sender, cert, chain, sslPolicyErrors) => { return true; };
            //clientHandler.SslProtocols = SslProtocols.Tls;
            //HttpClient client = new HttpClient(clientHandler);
            //_httpClient = client;

            _httpClient = httpClient;
        }

        public async Task<IList<ShareTypeViewModels>> LIST_AD_ST_ROOM_TYPE_MASTER()
        {
            try
            {
                string Url = $"{liveUrlViewModel.LiveURL}/api/ShareType/LIST_AD_ST_ROOM_TYPE_MASTER";
                HttpResponseMessage response = await _httpClient.GetAsync(Url);

                if (response.IsSuccessStatusCode)
                {
                    var Content = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<IList<ShareTypeViewModels>>(Content);
                }
                return null;
            }
            catch
            {
                throw;
            }
        }

        public async Task<IList<ROOM_SHARING_TYPE>> GetLIST_ROOM_SHARING_TYPE(int PROPERTY_ID)
        {
            try
            {
                string Url = $"{liveUrlViewModel.LiveURL}/api/ShareType/GetLIST_ROOM_SHARING_TYPE/{PROPERTY_ID}";
                HttpResponseMessage response = await _httpClient.GetAsync(Url);

                if (response.IsSuccessStatusCode)
                {
                    var Content = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<IList<ROOM_SHARING_TYPE>>(Content);
                }
                return null;
            }
            catch
            {
                throw;
            }
        }

        public async Task<bool> UpdateShareToggle(int ROOM_SHARING_TYPE_ID, int ACTIVE)
        {
            try
            {
                string url = $"{liveUrlViewModel.LiveURL}/api/ShareType/UpdateShareToggle/{ROOM_SHARING_TYPE_ID}/{ACTIVE}";

                var response = await _httpClient.PostAsync(url, null);

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();

                    return Convert.ToBoolean(content);
                }

                return false;
            }
            catch
            {
                throw;
            }
        }
    }
}
