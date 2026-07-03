using Newtonsoft.Json;
using Partner_app.ViewModels.Common;
using Partner_app.ViewModels.Food;
using Partner_app.ViewModels.Stay;
using System.Data;
using System.Net.Http.Json;

namespace Partner_app.Services.StayIn
{
    public class PropertyMasterServices : IPropertyMasterServices
    {

        public LiveUrlViewModel liveUrlViewModel = new LiveUrlViewModel();
        private readonly HttpClient _httpClient;
        public PropertyMasterServices(HttpClient httpClient)
        {
            //HttpClientHandler clientHandler = new HttpClientHandler();
            //clientHandler.ServerCertificateCustomValidationCallback += (sender, cert, chain, sslPolicyErrors) => { return true; };
            //clientHandler.SslProtocols = SslProtocols.Tls;
            //HttpClient client = new HttpClient(clientHandler);
            //_httpClient = client;

            _httpClient = httpClient;
        }


        public async Task<bool> ADDUPDATE_PROPERTYMASTER(PropertyMasterViewModels PropertyMasterVM, List<objAmenity_MappingViewModels> objAmenity_MappingViewModels, List<objRoomType> objRoomType)
        {
            try
            {

                string[] paramList = new string[3];
                paramList[0] = JsonConvert.SerializeObject(PropertyMasterVM);
                paramList[1] = JsonConvert.SerializeObject(objAmenity_MappingViewModels);
                paramList[2] = JsonConvert.SerializeObject(objRoomType);

                string url = $"{liveUrlViewModel.LiveURL}/api/PropertyMaster/ADDUPDATE_PROPERTYMASTER";
                var response = await _httpClient.PostAsJsonAsync(url, paramList);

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

        public async Task<bool> DeleteProperty_Master(int PROPERTY_ID, int USER_ID)
        {

            try
            {
                string Url = $"{liveUrlViewModel.LiveURL}/api/PropertyMaster/DeleteProperty_Master/{PROPERTY_ID}/{USER_ID}";
                HttpResponseMessage response = await _httpClient.GetAsync(Url);

                if (response.IsSuccessStatusCode)
                {
                    var Content = await response.Content.ReadAsStringAsync();
                    return Convert.ToBoolean(Content);
                }
                return false;
            }
            catch
            {
                throw;
            }
        }

        public async Task<PropertyMasterViewModels> GetProperty_MasterById(int PROPERTY_ID)
        {
            try
            {
                string Url = $"{liveUrlViewModel.LiveURL}/api/PropertyMaster/GetProperty_MasterById/{PROPERTY_ID}";
                HttpResponseMessage response = await _httpClient.GetAsync(Url);

                if (response.IsSuccessStatusCode)
                {
                    var Content = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<PropertyMasterViewModels>(Content);
                }
                return null;
            }
            catch
            {
                throw;
            }
        }

        public async Task<IList<PropertyMasterViewModels>> GetProperty_MasterList()
        {
            try
            {
                string Url = $"{liveUrlViewModel.LiveURL}/api/PropertyMaster/GetProperty_MasterList";
                HttpResponseMessage response = await _httpClient.GetAsync(Url);

                if (response.IsSuccessStatusCode)
                {
                    var Content = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<IList<PropertyMasterViewModels>>(Content);
                }
                return null;
            }
            catch
            {
                throw;
            }
        }

        public async Task<PropertyMasterViewModels> GetProperty_ById(int USER_ID, int PROPERTY_TYPE_ID)
        {
            try
            {
                string Url = $"{liveUrlViewModel.LiveURL}/api/PropertyMaster/GetProperty_ById/{USER_ID}/{PROPERTY_TYPE_ID}";
                HttpResponseMessage response = await _httpClient.GetAsync(Url);

                if (response.IsSuccessStatusCode)
                {
                    var Content = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<PropertyMasterViewModels>(Content);
                }
                return null;
            }
            catch
            {
                throw;
            }
        }

        public async Task<IList<MFViewModels>> MF_HOSTELTYPE_MASTERList()
        {
            try
            {
                string Url = $"{liveUrlViewModel.LiveURL}/api/PropertyMaster/MF_HOSTELTYPE_MASTERList";
                HttpResponseMessage response = await _httpClient.GetAsync(Url);

                if (response.IsSuccessStatusCode)
                {
                    var Content = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<IList<MFViewModels>>(Content);
                }
                return null;
            }
            catch
            {
                throw;
            }
        }

        public async Task<bool> ToggleOnOff_PropertyMaster(int PROPERTY_ID, int ACTIVE)
        {
            try
            {
                var param = new
                {
                    PROPERTY_ID = PROPERTY_ID,
                    ACTIVE = ACTIVE
                };

                string url = $"{liveUrlViewModel.LiveURL}/api/PropertyMaster/ToggleOnOff_PropertyMaster/{PROPERTY_ID}/{ACTIVE}";

                var response = await _httpClient.PostAsJsonAsync(url, param);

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
