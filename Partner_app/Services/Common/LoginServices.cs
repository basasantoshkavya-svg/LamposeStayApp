using Newtonsoft.Json;
using Partner_app.ViewModels.Common;
using Partner_app.ViewModels.Food;
using System.Text;

namespace Partner_app.Services.Common
{
    public class LoginServices : ILoginServices
    {


        public LiveUrlViewModel liveUrlViewModel = new LiveUrlViewModel();
        private readonly HttpClient _httpClient;
        public LoginServices(HttpClient httpClient)
        {
            //HttpClientHandler clientHandler = new HttpClientHandler();
            //clientHandler.ServerCertificateCustomValidationCallback += (sender, cert, chain, sslPolicyErrors) => { return true; };
            //clientHandler.SslProtocols = SslProtocols.Tls;
            //HttpClient client = new HttpClient(clientHandler);
            //_httpClient = client;

            _httpClient = httpClient;
        }

        //public async Task<string> VerifyOTPLoginAsync(string PhoneNumber, string OTP)
        //{
        //    try
        //    {
        //        var model = new LoginViewModels
        //        {
        //            PhoneNumber = PhoneNumber,
        //            OTP = OTP
        //        };

        //        var json = JsonConvert.SerializeObject(model);
        //        var content = new StringContent(json, Encoding.UTF8, "application/json");

        //        string url = $"{liveUrlViewModel.LiveURL}/api/Login/VerifyOTP/{PhoneNumber}/{OTP}";

        //        HttpResponseMessage response = await _httpClient.PostAsync(url, content);

        //        if (response.IsSuccessStatusCode)
        //        {
        //            var responseContent = await response.Content.ReadAsStringAsync();
        //            return responseContent; // SUCCESS / Invalid OTP etc.
        //        }
        //        else
        //        {
        //            return "FAILED";
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        System.Diagnostics.Debug.WriteLine(ex.ToString());
        //        return $"EXCEPTION: {ex.Message}";
        //    }
        //}

        public async Task<string> SendOTPAsync(string PhoneNumber)
        {
            try
            {
                string url = $"{liveUrlViewModel.LiveURL}/api/Login/SendOTP/{PhoneNumber}";

                // GET request (NO BODY)
                HttpResponseMessage response = await _httpClient.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    var responseContent = await response.Content.ReadAsStringAsync();
                    return responseContent;
                }
                else
                {
                    return "FAILED";
                }
            }
            catch (Exception ex)
            {
                return "ERROR: " + ex.Message;
            }

        }

        public async Task<LoginResponseViewModel> VerifyOTPAsync(LoginViewModels model)
        {
            try
            {
                // Convert model → JSON
                var jsonData =
                    JsonConvert.SerializeObject(model);

                var content = new StringContent(
                    jsonData,
                    Encoding.UTF8,
                    "application/json");

                string url =
                    $"{liveUrlViewModel.LiveURL}/api/Login/VerifyOTP";

                // Call API
                HttpResponseMessage response =
                    await _httpClient.PostAsync(url, content);

                if (response.IsSuccessStatusCode)
                {
                    var json =
                        await response.Content.ReadAsStringAsync();

                    // Deserialize response
                    return JsonConvert.DeserializeObject<LoginResponseViewModel>(json);
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("OTP Verify Failed: " + ex.Message);
            }
        }

        public async Task<IList<MFViewModels>> MF_Module_MASTERList()
        {
            try
            {
                //   LiveUr
                string Url = $"{liveUrlViewModel.LiveURL}/api/Login/MF_Module_MASTERList";
                // client.BaseAddress = new Uri(Url);
                HttpResponseMessage response = await _httpClient.GetAsync(Url);
                if (response.IsSuccessStatusCode)
                {
                    var Content = await response.Content.ReadAsStringAsync();
                    var info = JsonConvert.DeserializeObject<List<MFViewModels>>(Content);
                    return (IList<MFViewModels>)await Task.FromResult(info);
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

        public async Task<IList<MFViewModels>> PartnerType_MASTERList()
        {
            try
            {
                //   LiveUr
                string Url = $"{liveUrlViewModel.LiveURL}/api/Login/PartnerType_MASTERList";
                // client.BaseAddress = new Uri(Url);
                HttpResponseMessage response = await _httpClient.GetAsync(Url);
                if (response.IsSuccessStatusCode)
                {
                    var Content = await response.Content.ReadAsStringAsync();
                    var info = JsonConvert.DeserializeObject<List<MFViewModels>>(Content);
                    return (IList<MFViewModels>)await Task.FromResult(info);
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
        public async Task<IList<MFViewModels>> MF_orderstatus_MASTERList(int RESTAURANT_ID)
        {
            try
            {
                //   LiveUr
                string Url = $"{liveUrlViewModel.LiveURL}/api/Login/MF_orderstatus_MASTERList/{RESTAURANT_ID}";
                // client.BaseAddress = new Uri(Url);
                HttpResponseMessage response = await _httpClient.GetAsync(Url);
                if (response.IsSuccessStatusCode)
                {
                    var Content = await response.Content.ReadAsStringAsync();
                    var info = JsonConvert.DeserializeObject<List<MFViewModels>>(Content);
                    return (IList<MFViewModels>)await Task.FromResult(info);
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



        public async Task<bool> AddUpdateUser_MASTER(UserMasterViewModels UserMaster)
        {
            try
            {
                var result1 = JsonConvert.SerializeObject(UserMaster);
                var content = new StringContent(result1, Encoding.UTF8, "application/json");
                //var List<UnitMasterViewModels>info = JsonConvert.DeserializeObject<List<UnitMasterViewModels>>(Content);
                string Url = $"{liveUrlViewModel.LiveURL}/api/Login/AddUpdateUser_MASTER";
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
        public async Task<UserMasterViewModels> GetUser_ById(int USER_ID)
        {
            try
            {
                string Url = $"{liveUrlViewModel.LiveURL}/api/Login/GetUser_ById/{USER_ID}";
                HttpResponseMessage response = await _httpClient.GetAsync(Url);

                if (response.IsSuccessStatusCode)
                {
                    var Content = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<UserMasterViewModels>(Content);
                }
                return null;
            }
            catch
            {
                throw;
            }
        }
        public async Task<IList<UserMasterViewModels>> GetUser_List(int USER_ID)
        {
            try
            {
                string Url = $"{liveUrlViewModel.LiveURL}/api/Login/GetUser_List/{USER_ID}";

                HttpResponseMessage response = await _httpClient.GetAsync(Url);

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<List<UserMasterViewModels>>(content);
                }

                return null;
            }
            catch
            {
                throw;
            }
        }

        public Task<IList<UserMasterViewModels>> GETUSER_TYPE_DD()
        {
            throw new NotImplementedException();
        }




        public async Task<IList<MFViewModels>> MF_BOOK_STATUS_MASTERList(int PROPERTY_ID)
        {
            try
            {
                //   LiveUr
                string Url = $"{liveUrlViewModel.LiveURL}/api/Login/MF_BOOK_STATUS_MASTERList/{PROPERTY_ID}";
                // client.BaseAddress = new Uri(Url);
                HttpResponseMessage response = await _httpClient.GetAsync(Url);
                if (response.IsSuccessStatusCode)
                {
                    var Content = await response.Content.ReadAsStringAsync();
                    var info = JsonConvert.DeserializeObject<List<MFViewModels>>(Content);
                    return (IList<MFViewModels>)await Task.FromResult(info);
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
