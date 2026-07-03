using Newtonsoft.Json;
using Partner_app.ViewModels.Food;
using Partner_app.ViewModels.Stay;
using System.Net.Http;
using System.Text;

namespace Partner_app.Services.StayIn
{
    public class PropertyGroupServices : IPropertyGroupServices
    {

        public LiveUrlViewModel liveUrlViewModel = new LiveUrlViewModel();
        private readonly HttpClient _httpClient;
        public PropertyGroupServices(HttpClient httpClient)
        {
            //HttpClientHandler clientHandler = new HttpClientHandler();
            //clientHandler.ServerCertificateCustomValidationCallback += (sender, cert, chain, sslPolicyErrors) => { return true; };
            //clientHandler.SslProtocols = SslProtocols.Tls;
            //HttpClient client = new HttpClient(clientHandler);
            //_httpClient = client;

            _httpClient = httpClient;
        }


        public async Task<int> ADDUPDATE_PropertyGROUP(PropertyGroupViewModels PropertyGroupVm)
        {
            var result1 = JsonConvert.SerializeObject(PropertyGroupVm);
            var content = new StringContent(result1, Encoding.UTF8, "application/json");

            string Url = $"{liveUrlViewModel.LiveURL}/api/PropertyGroup/ADDUPDATE_PropertyGROUP";

            HttpResponseMessage response = await _httpClient.PostAsync(Url, content);

            if (response.IsSuccessStatusCode)
            {
                var Content = await response.Content.ReadAsStringAsync();
                return Convert.ToInt32(Content);
            }

            return 0;
        }

        public async Task<PropertyGroupViewModels> PropertyGROUP_MASTERById(int USER_ID)
        {
            try

            {
                string Url = $"{liveUrlViewModel.LiveURL}/api/PropertyGroup/PropertyGROUP_MASTERById/{USER_ID}";
                HttpResponseMessage response = await _httpClient.GetAsync(Url);
                if (response.IsSuccessStatusCode)
                {
                    var Content = await response.Content.ReadAsStringAsync();
                    var info = JsonConvert.DeserializeObject<PropertyGroupViewModels>(Content);
                    return (PropertyGroupViewModels)await Task.FromResult(info);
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
    }
}
