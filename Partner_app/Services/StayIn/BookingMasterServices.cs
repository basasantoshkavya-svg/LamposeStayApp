using Newtonsoft.Json;
using Partner_app.ViewModels.Food;
using Partner_app.ViewModels.Stay;
using System.Text;

namespace Partner_app.Services.StayIn
{
    public class BookingMasterServices:IBookingMasterServices
    {
        public LiveUrlViewModel liveUrlViewModel = new LiveUrlViewModel();
        private readonly HttpClient _httpClient;
        public BookingMasterServices(HttpClient httpClient)
        {
            //HttpClientHandler clientHandler = new HttpClientHandler();
            //clientHandler.ServerCertificateCustomValidationCallback += (sender, cert, chain, sslPolicyErrors) => { return true; };
            //clientHandler.SslProtocols = SslProtocols.Tls;
            //HttpClient client = new HttpClient(clientHandler);
            //_httpClient = client;

            _httpClient = httpClient;
        }

        //public async Task<bool> AddUpdate_Booking(BookingMasterViewModels bookingVm)
        //{
        //    try
        //    {
        //        var result1 = JsonConvert.SerializeObject(bookingVm);
        //        var content = new StringContent(result1, Encoding.UTF8, "application/json");
        //        string Url = $"{liveUrlViewModel.LiveURL}/api/BookingMaster/AddUpdate_Booking";
        //        // client.BaseAddress = new Uri(Url);
        //        HttpResponseMessage response = await _httpClient.PostAsync(Url, content);
        //        if (response.IsSuccessStatusCode)
        //        {
        //            var Content = await response.Content.ReadAsStringAsync();

        //            return await Task.FromResult(Convert.ToBoolean(Content));
        //        }
        //        else
        //        {
        //            return false;
        //        }
        //    }
        //    catch
        //    {
        //        throw;
        //    }
        //}

        public async Task<int> AddUpdate_Booking(BookingMasterViewModels bookingVm)
        {
            var result1 = JsonConvert.SerializeObject(bookingVm);
            var content = new StringContent(result1, Encoding.UTF8, "application/json");

            string Url = $"{liveUrlViewModel.LiveURL}/api/BookingMaster/AddUpdate_Booking";

            HttpResponseMessage response = await _httpClient.PostAsync(Url, content);

            if (response.IsSuccessStatusCode)
            {
                var Content = await response.Content.ReadAsStringAsync();

                return Convert.ToInt32(Content);
            }
            else
            {
                return 0;
            }
        }
        public async Task<BookingMasterViewModels> BOOKING_MASTER_BYID(int BOOKING_ID)
        {
            try

            {
                string Url = $"{liveUrlViewModel.LiveURL}/api/BookingMaster/BOOKING_MASTER_BYID/{BOOKING_ID}";
                HttpResponseMessage response = await _httpClient.GetAsync(Url);
                if (response.IsSuccessStatusCode)
                {
                    var Content = await response.Content.ReadAsStringAsync();
                    var info = JsonConvert.DeserializeObject<BookingMasterViewModels>(Content);
                    return (BookingMasterViewModels)await Task.FromResult(info);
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

        public async Task<IList<BookingMasterViewModels>> GETLIST_STP_BOOKING_MASTER(int PROPERTY_ID, int USER_ID, int id , string SearchText)
        {
            
            try
            {
                string search = string.IsNullOrEmpty(SearchText) ? "null" : SearchText;

                string Url = $"{liveUrlViewModel.LiveURL}/api/BookingMaster/GETLIST_STP_BOOKING_MASTER/{PROPERTY_ID}/{USER_ID}/{id}/{search}";
                HttpResponseMessage response = await _httpClient.GetAsync(Url);

                if (response.IsSuccessStatusCode)
                {
                    var Content = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<IList<BookingMasterViewModels>>(Content);
                }
                return null;
            }
            catch
            {
                throw;
            }
        }

        public async Task<BookingMasterViewModels> GET_PoP_BOOKING_MASTER_BYID(int PROPERTY_ID, int BOOKING_STATUS)
        {
            try

            {
                string Url = $"{liveUrlViewModel.LiveURL}/api/BookingMaster/PoP_BOOKING_MASTER_BYID/{PROPERTY_ID}/{BOOKING_STATUS}";
                HttpResponseMessage response = await _httpClient.GetAsync(Url);
                if (response.IsSuccessStatusCode)
                {
                    var Content = await response.Content.ReadAsStringAsync();
                    var info = JsonConvert.DeserializeObject<BookingMasterViewModels>(Content);
                    return (BookingMasterViewModels)await Task.FromResult(info);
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
