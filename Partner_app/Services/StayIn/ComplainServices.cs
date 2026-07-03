using Newtonsoft.Json;
using Partner_app.ViewModels.Food;
using Partner_app.ViewModels.Stay;
using System.Net.Http;
using System.Text;

namespace Partner_app.Services.StayIn
{
    public class ComplainServices : IComplainServices
    {
        public LiveUrlViewModel liveUrlViewModel = new LiveUrlViewModel();
        private readonly HttpClient _httpClient;
        public ComplainServices(HttpClient httpClient)
        {
            //HttpClientHandler clientHandler = new HttpClientHandler();
            //clientHandler.ServerCertificateCustomValidationCallback += (sender, cert, chain, sslPolicyErrors) => { return true; };
            //clientHandler.SslProtocols = SslProtocols.Tls;
            //HttpClient client = new HttpClient(clientHandler);
            //_httpClient = client;

            _httpClient = httpClient;
        }
        public async Task<bool> AddUpdateComplaintCategory(ComplainViewModels complaintsvm)
        {
            try
            {
                var result1 = JsonConvert.SerializeObject(complaintsvm);
                var content = new StringContent(result1, Encoding.UTF8, "application/json");
                string Url = $"{liveUrlViewModel.LiveURL}/api/Complains/AddUpdateComplaintCategory";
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

        public async Task<ComplainViewModels> GetComplaintCategory_ById(int CATEGORY_ID)
        {
            try

            {
                string Url = $"{liveUrlViewModel.LiveURL}/api/Complains/GetComplaintCategory_ById/{CATEGORY_ID}";
                HttpResponseMessage response = await _httpClient.GetAsync(Url);
                if (response.IsSuccessStatusCode)
                {
                    var Content = await response.Content.ReadAsStringAsync();
                    var info = JsonConvert.DeserializeObject<ComplainViewModels>(Content);
                    return (ComplainViewModels)await Task.FromResult(info);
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

        public async Task<IList<ComplainViewModels>> GetListOf_ComplaintCategory()
        {
            try
            {
                string Url = $"{liveUrlViewModel.LiveURL}/api/Complains/GetListOf_ComplaintCategory";
                HttpResponseMessage response = await _httpClient.GetAsync(Url);

                if (response.IsSuccessStatusCode)
                {
                    var Content = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<IList<ComplainViewModels>>(Content);
                }
                return null;
            }
            catch
            {
                throw;
            }
        }

        public async Task<bool> AddUpdate_Complaint(RaiseComplaintViewModels raiseVm)
        {
            try
            {
                var result1 = JsonConvert.SerializeObject(raiseVm);
                var content = new StringContent(result1, Encoding.UTF8, "application/json");
                string Url = $"{liveUrlViewModel.LiveURL}/api/Complains/AddUpdate_Complaint";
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

        public async Task<RaiseComplaintViewModels> Get_Complaint_ById(int COMPLAINT_ID)
        {
            try

            {
                string Url = $"{liveUrlViewModel.LiveURL}/api/InventoryMaster/Get_Complaint_ById/{COMPLAINT_ID}";
                HttpResponseMessage response = await _httpClient.GetAsync(Url);
                if (response.IsSuccessStatusCode)
                {
                    var Content = await response.Content.ReadAsStringAsync();
                    var info = JsonConvert.DeserializeObject<RaiseComplaintViewModels>(Content);
                    return (RaiseComplaintViewModels)await Task.FromResult(info);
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

        public async Task<IList<RaiseComplaintViewModels>> GetListOf_Complaints()
        {
            try
            {
                string Url = $"{liveUrlViewModel.LiveURL}/api/Complains/GetListOf_Complaints";
                HttpResponseMessage response = await _httpClient.GetAsync(Url);

                if (response.IsSuccessStatusCode)
                {
                    var Content = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<IList<RaiseComplaintViewModels>>(Content);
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
