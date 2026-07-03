using Newtonsoft.Json;
using Partner_app.ViewModels.Common;
using Partner_app.ViewModels.Food;
using Partner_app.ViewModels.Stay;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Text;

namespace Partner_app.Services.Common
{
    public class ReferalServices :IReferalServices
    {
        public LiveUrlViewModel liveUrlViewModel = new LiveUrlViewModel();
        private readonly HttpClient _httpClient;
        public ReferalServices(HttpClient httpClient)
        {
            //HttpClientHandler clientHandler = new HttpClientHandler();
            //clientHandler.ServerCertificateCustomValidationCallback += (sender, cert, chain, sslPolicyErrors) => { return true; };
            //clientHandler.SslProtocols = SslProtocols.Tls;
            //HttpClient client = new HttpClient(clientHandler);
            //_httpClient = client;

            _httpClient = httpClient;
        }

        public async Task<bool> AddReferral(ReferalViewModels ReferralVm)
        {
            try
            {
                var result1 = JsonConvert.SerializeObject(ReferralVm);
                var content = new StringContent(result1, Encoding.UTF8, "application/json");
                string Url = $"{liveUrlViewModel.LiveURL}/api/Referal/AddReferral";
                // client.BaseAddress = new Uri(Url);
                HttpResponseMessage response = await _httpClient.PostAsync(Url, content);
                if (response.IsSuccessStatusCode)
                {
                    var Content = await response.Content.ReadAsStringAsync();

                    return await Task.FromResult(Convert.ToBoolean(Content));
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

        public async Task<ReferalViewModels> Get_ReferralMaster_ByReferralCode(string ReferralCode)
        {
            try

            {
                string Url = $"{liveUrlViewModel.LiveURL}/api/Referal/Get_ReferralMaster_ByReferralCode/{ReferralCode}";
                HttpResponseMessage response = await _httpClient.GetAsync(Url);
                if (response.IsSuccessStatusCode)
                {
                    var Content = await response.Content.ReadAsStringAsync();
                    var info = JsonConvert.DeserializeObject<ReferalViewModels>(Content);
                    return (ReferalViewModels)await Task.FromResult(info);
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

        public async Task<ReferalViewModels> Get_ReferralMaster_ByUserId(int User_Id)
        {
            try

            {
                string Url = $"{liveUrlViewModel.LiveURL}/api/Referal/Get_ReferralMaster_ByUserId/{User_Id}";
                HttpResponseMessage response = await _httpClient.GetAsync(Url);
                if (response.IsSuccessStatusCode)
                {
                    var Content = await response.Content.ReadAsStringAsync();
                    var info = JsonConvert.DeserializeObject<ReferalViewModels>(Content);
                    return (ReferalViewModels)await Task.FromResult(info);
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
