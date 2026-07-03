using Newtonsoft.Json;
using Partner_app.ViewModels.Food;
using System.Net.Http;
using System.Text;

namespace Partner_app.Services
{
    public class BankDetailsServices : IBankDetaiServices
    {
        public LiveUrlViewModel liveUrlViewModel = new LiveUrlViewModel();
        private readonly HttpClient _httpClient;
        public BankDetailsServices(HttpClient httpClient)
        {
            //HttpClientHandler clientHandler = new HttpClientHandler();
            //clientHandler.ServerCertificateCustomValidationCallback += (sender, cert, chain, sslPolicyErrors) => { return true; };
            //clientHandler.SslProtocols = SslProtocols.Tls;
            //HttpClient client = new HttpClient(clientHandler);
            //_httpClient = client;

            _httpClient = httpClient;
        }
        public async Task<bool> ADDUPDATE_BANKDETAILS(BankDetailsViewModels BankDetails)
        {
            try
            {
                var result1 = JsonConvert.SerializeObject(BankDetails);
                var content = new StringContent(result1, Encoding.UTF8, "application/json");
                //var List<UnitMasterViewModels>info = JsonConvert.DeserializeObject<List<UnitMasterViewModels>>(Content);
                string Url = $"{liveUrlViewModel.LiveURL}/api/BankDetails/ADDUPDATE_BANKDETAILS";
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

        public Task<BankDetailsViewModels> GetBANK_DETAILS_ById(int BANK_ID)
        {
            throw new NotImplementedException();
        }

        public Task<IList<BankDetailsViewModels>> GetListOf_UserBankDetails()
        {
            throw new NotImplementedException();
        }

        public async Task<BankDetailsViewModels> BANK_DETAILS_BYID_USER(int USER_ID)
        {
            try

            {
                string Url = $"{liveUrlViewModel.LiveURL}/api/BankDetails/BANK_DETAILS_BYID_USER/{USER_ID}";
                HttpResponseMessage response = await _httpClient.GetAsync(Url);
                if (response.IsSuccessStatusCode)
                {
                    var Content = await response.Content.ReadAsStringAsync();
                    var info = JsonConvert.DeserializeObject<BankDetailsViewModels>(Content);
                    return (BankDetailsViewModels)await Task.FromResult(info);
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
