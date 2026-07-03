using Newtonsoft.Json;
using Partner_app.ViewModels.Food;
using Partner_app.ViewModels.Stay;

namespace Partner_app.Services.StayIn
{
    public class AmenityMappingServices : IAmenityMappingServices
    {
        public LiveUrlViewModel liveUrlViewModel = new LiveUrlViewModel();
        private readonly HttpClient _httpClient;
        public AmenityMappingServices(HttpClient httpClient)
        {
            //HttpClientHandler clientHandler = new HttpClientHandler();
            //clientHandler.ServerCertificateCustomValidationCallback += (sender, cert, chain, sslPolicyErrors) => { return true; };
            //clientHandler.SslProtocols = SslProtocols.Tls;
            //HttpClient client = new HttpClient(clientHandler);
            //_httpClient = client;

            _httpClient = httpClient;
        }

        public async Task<Amenity_MappingViewModels> Get_AMENITYMAPPING_BYID(int ID)
        {
            try

            {
                string Url = $"{liveUrlViewModel.LiveURL}/api/AmenityMapping/GetListOf_AmenityMaster";
                HttpResponseMessage response = await _httpClient.GetAsync(Url);
                if (response.IsSuccessStatusCode)
                {
                    var Content = await response.Content.ReadAsStringAsync();
                    var info = JsonConvert.DeserializeObject<Amenity_MappingViewModels>(Content);
                    return (Amenity_MappingViewModels)await Task.FromResult(info);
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

        public async Task<IList<Amenity_MappingViewModels>> GetListOf_AMENITYMAPPING(int PROPERTY_ID)
        {
            try
            {
                string Url = $"{liveUrlViewModel.LiveURL}/api/AmenityMapping/GetListOf_AMENITYMAPPING/{PROPERTY_ID}";
                HttpResponseMessage response = await _httpClient.GetAsync(Url);

                if (response.IsSuccessStatusCode)
                {
                    var Content = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<IList<Amenity_MappingViewModels>>(Content);
                }
                return null;
            }
            catch
            {
                throw;
            }
        }

        public async Task<IList<AmenityMasterViewModels>> GetListOf_AmenityMaster()
        {
            try
            {
                string Url = $"{liveUrlViewModel.LiveURL}/api/AmenityMapping/GetListOf_AmenityMaster";
                HttpResponseMessage response = await _httpClient.GetAsync(Url);

                if (response.IsSuccessStatusCode)
                {
                    var Content = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<IList<AmenityMasterViewModels>>(Content);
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
