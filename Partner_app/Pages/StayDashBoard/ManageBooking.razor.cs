using Blazored.LocalStorage;
using Blazored.Toast.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;
using Partner_app.Services.Common;
using Partner_app.Services.StayIn;
using Partner_app.Utilities;
using Partner_app.ViewModels.Common;
using Partner_app.ViewModels.Stay;
using System;
using System.Net;

namespace Partner_app.Pages.StayDashBoard
{
    public partial class ManageBooking : IDisposable
    {
        UserMasterViewModels UserVM = new UserMasterViewModels();
        BookingMasterViewModels bookvm = new BookingMasterViewModels();
        public List<BookingMasterViewModels> ManageBook = new List<BookingMasterViewModels>();
        public List<MFViewModels> BookingStatus = new List<MFViewModels>();
        LoginViewModels loginViewModels = new LoginViewModels();
        private bool showModal { get; set; }
        private bool showModalcompleted { get; set; }
        private BookingMasterViewModels selectedBooking = new();
        [Inject] public NavigationManager NavigationManager { get; set; }
        [Inject] IBookingMasterServices BookingMasterServices { get; set; }
        [Inject] ILoginServices LoginServices { get; set; }
        [Inject] ILocalStorageService localStorage { get; set; }
        [Inject] IJSRuntime JS { get; set; }
        [Inject] public IToastService ToastService { get; set; }
        [Inject] IFirebaseStorageService FirebaseStorageService { get; set; }
        [Parameter] public string PropertyId { get; set; }
        private System.Threading.Timer? _timer;
        public int USER_ID;
        public int PROPERTY_ID { get; set; }
        public int SelectedStatusId = 0;
        public bool showConfirmPopup { get; set; }
        public int BookId;
        protected override async Task OnInitializedAsync()
        {
            
            var token = await localStorage.GetItemAsync<string>("Lampose.Stay.partner_token");
            USER_ID = JwtHelper.GetUserId(token);
            PROPERTY_ID = Convert.ToInt32(EncodeAndDecode.DecodeFrom64(PropertyId));
            SelectedStatusId = 19;
                await BookingStatusLst(PROPERTY_ID);
            await ManageBookings(PROPERTY_ID, 0, SelectedStatusId, SearchText);
            StartAutoRefresh();
        }
        #region Search
        async Task OnSearch()
        {
            await ManageBookings(PROPERTY_ID, 0, SelectedStatusId, SearchText);
        }
        string _searchText;

        public string SearchText
        {
            get => _searchText;
            set
            {
                var newValue = string.IsNullOrWhiteSpace(value) ? "" : value.Trim();

                if (_searchText == newValue) return; 

                _searchText = newValue;
                _ = OnSearch();
            }
        }
        #endregion
        private void StartAutoRefresh()
        {
            if (_timer != null)
                return;

            _timer = new System.Threading.Timer(async _ =>
            {
                await InvokeAsync(async () =>
                {
                    await BookingStatusLst(PROPERTY_ID);
                    await ManageBookings(PROPERTY_ID, 0, SelectedStatusId, SearchText);

                });

            }, null, 0, 3000);
        }
        public void Dispose()
        {
            _timer?.Dispose();
            _timer = null;
        }
        public async Task LoadList(int Id)
        {
            SelectedStatusId = Id;
            await ManageBookings(PROPERTY_ID, 0, Id , SearchText);
        }

        public async Task ManageBookings(int PROPERTY_ID, int USER_ID, int Id , string SearchText)
        {
            ManageBook = new List<BookingMasterViewModels>();

            var result = await BookingMasterServices.GETLIST_STP_BOOKING_MASTER(PROPERTY_ID, USER_ID, Id, SearchText);

            if (result != null)
            {
                ManageBook = result.ToList();
            }

            StateHasChanged();
        }

        public async Task BookingStatusLst(int PROPERTY_ID)
        {
            BookingStatus = new List<MFViewModels>();

            var result = await LoginServices.MF_BOOK_STATUS_MASTERList(PROPERTY_ID);

            if (result != null)
            {
                BookingStatus = result.ToList();
            }

            StateHasChanged();
        }

        //public async Task HandleSumbit(int bookingstatusid, int bookingid)
        //{
        //    try
        //    {

        //        if (bookvm.BOOKING_STATUS == 22)
        //        {
        //        }
        //        else if (selectedFile != null)
        //        {
        //            bookvm.aadhar_image =
        //                await FirebaseStorageService.UploadImageAsync(selectedFile);
        //        }

        //        bookvm.BOOKING_STATUS = bookingstatusid;

        //        bookvm.aadhar_image ??= "";
        //        bookvm.AADHAR_number ??= "";
        //        bookvm.ADDRESS ??= "";
        //        bookvm.PROPERTYNAME ??= "";
        //        bookvm.BookingStatusName ??= "";
        //        bookvm.PropertyAddress ??= "";
        //        loginViewModels.OTP =
        //            $"{otp1}{otp2}{otp3}{otp4}{otp5}{otp6}";

        //        loginViewModels.PhoneNumber = bookvm.UserNumber;
        //        loginViewModels.User_Type_Id = bookvm.User_Type_Id;

        //        if (string.IsNullOrWhiteSpace(loginViewModels.OTP))
        //        {
        //            ToastService.ShowError("Please enter OTP");


        //            return;
        //        }

        //        if (loginViewModels.OTP.Length != 6)
        //        {
        //            ToastService.ShowError(
        //                "Please enter complete 6-digit OTP");


        //            return;
        //        }

        //        var result3 =
        //            await LoginServices.VerifyOTPAsync(loginViewModels);

        //        if (result3 == null)
        //        {
        //            ToastService.ShowError(
        //                "Invalid OTP. Please try again.");


        //            return;
        //        }

        //        await BookingMasterServices.AddUpdate_Booking(bookvm);

        //        var bookingTask =
        //            BookingStatusLst(PROPERTY_ID);

        //        var manageTask =
        //            ManageBookings(PROPERTY_ID, 0, SelectedStatusId, SearchText);

        //        await Task.WhenAll(bookingTask, manageTask);

        //        showModal = false;

        //        StateHasChanged();
        //    }
        //    catch (Exception ex)
        //    {
        //        ToastService.ShowError(
        //            $"Error: {ex.Message}");
        //    }
        //    finally
        //    {
        //    }
        //}
        public async Task HandleSumbit(int bookingstatusid, int bookingid)
        {
            try
            {
                bookvm.BOOKING_STATUS = bookingstatusid;

                // Only upload image when status is NOT 22
                if (bookvm.BOOKING_STATUS != 22 && selectedFile != null)
                {
                    bookvm.aadhar_image =
                        await FirebaseStorageService.UploadImageAsync(selectedFile);
                }

                bookvm.aadhar_image ??= "";
                bookvm.AADHAR_number ??= "";
                bookvm.ADDRESS ??= "";
                bookvm.PROPERTYNAME ??= "";
                bookvm.BookingStatusName ??= "";
                bookvm.PropertyAddress ??= "";

                // OTP verification only when status is NOT 22
                if (bookvm.BOOKING_STATUS != 22)
                {
                    loginViewModels.OTP =
                        $"{otp1}{otp2}{otp3}{otp4}{otp5}{otp6}";

                    loginViewModels.PhoneNumber = bookvm.UserNumber;
                    loginViewModels.User_Type_Id = bookvm.User_Type_Id;

                    if (string.IsNullOrWhiteSpace(loginViewModels.OTP))
                    {
                        ToastService.ShowError("Please enter OTP");
                        return;
                    }

                    if (loginViewModels.OTP.Length != 6)
                    {
                        ToastService.ShowError("Please enter complete 6-digit OTP");
                        return;
                    }

                    var result3 =
                        await LoginServices.VerifyOTPAsync(loginViewModels);

                    if (result3 == null)
                    {
                        ToastService.ShowError("Invalid OTP. Please try again.");
                        return;
                    }
                }

                // Save Booking
                await BookingMasterServices.AddUpdate_Booking(bookvm);

                await Task.WhenAll(
                    BookingStatusLst(PROPERTY_ID),
                    ManageBookings(PROPERTY_ID, 0, SelectedStatusId, SearchText)
                );

                showModal = false;
                StateHasChanged();
            }
            catch (Exception ex)
            {
                ToastService.ShowError($"Error: {ex.Message}");
            }
        }

        //public async Task HandleSumbit(int bookingstatusid, int bookingid)
        //{

        //    if (selectedFile != null)
        //    {
        //        bookvm.aadhar_image =
        //            await FirebaseStorageService.UploadImageAsync(selectedFile);
        //    }

        //    bookvm.BOOKING_STATUS = bookingstatusid;
        //    bookvm.aadhar_image = string.IsNullOrWhiteSpace(bookvm.aadhar_image) ? "" : bookvm.aadhar_image;
        //    bookvm.AADHAR_number = string.IsNullOrWhiteSpace(bookvm.AADHAR_number) ? "" : bookvm.AADHAR_number;
        //    bookvm.ADDRESS = string.IsNullOrWhiteSpace(bookvm.ADDRESS) ? "" : bookvm.ADDRESS;
        //    bookvm.PROPERTYNAME = string.IsNullOrWhiteSpace(bookvm.PROPERTYNAME) ? "" : bookvm.PROPERTYNAME;
        //    bookvm.BookingStatusName = string.IsNullOrWhiteSpace(bookvm.BookingStatusName) ? "" : bookvm.BookingStatusName;

        //    #region otp

        //    loginViewModels.OTP =
        //       $"{otp1}{otp2}{otp3}{otp4}{otp5}{otp6}";
        //    loginViewModels.PhoneNumber = bookvm.UserNumber;
        //    loginViewModels.User_Type_Id = bookvm.User_Type_Id;

        //    if (string.IsNullOrWhiteSpace(loginViewModels.OTP))
        //    {
        //        ToastService.ShowError("Please enter OTP");
        //        return;
        //    }

        //    if (loginViewModels.OTP.Length != 6)
        //    {
        //        ToastService.ShowError(
        //            "Please enter complete 6-digit OTP");
        //        return;
        //    }

        //    try
        //    {
        //        var result3 =
        //            await LoginServices
        //                .VerifyOTPAsync(loginViewModels);

        //        if (result3 != null)
        //        {
        //            await JS.InvokeVoidAsync("showLoader");
        //            var result = await BookingMasterServices.AddUpdate_Booking(bookvm);

        //            await Task.WhenAll(BookingStatusLst(PROPERTY_ID), ManageBookings(PROPERTY_ID, 0, SelectedStatusId, SearchText));

        //            await JS.InvokeVoidAsync("hideLoader");
        //            showModal = false;
        //            StateHasChanged();




        //        }
        //        else
        //        {
        //            ToastService.ShowError(
        //                "Invalid OTP. Please try again.");
        //            StateHasChanged();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ToastService.ShowError(
        //            $"Error verifying OTP: {ex.Message}");
        //    }

        //    #endregion

        //}

        public async Task BOOKING_MASTER_BYID(int id  ,int BOOKING_ID)
        {
            var result = await BookingMasterServices.BOOKING_MASTER_BYID(BOOKING_ID);
            if (result != null)
            {
                bookvm = result;
                if (id == 0)
                {
                    if (bookvm.BOOKING_STATUS == 20)
                    {
                        PreviewImage = null;
                        showModal = true;
                    }
                    if (bookvm.BOOKING_STATUS == 21)
                    {
                        showModalcompleted = true;
                    }
                }
            }
            StateHasChanged();
        }

        public async Task GetUser_ById(int USER_ID)
        {

            var result = await LoginServices.GetUser_ById(USER_ID);
            if (result != null)
            {
                UserVM = result;
            }

        }


        //private async Task OpenPopupIfAllowed(BookingMasterViewModels item)
        //{
        //    if(item.BOOKING_STATUS == 20)
        //    {
        //         PreviewImage = null;
                
        //        await BOOKING_MASTER_BYID(item.BOOKING_ID);
        //        showModal = true;
        //    }
        //    if (item.BOOKING_STATUS == 21)
        //    {
                
        //        await BOOKING_MASTER_BYID(item.BOOKING_ID);
        //        showModalcompleted = true;
        //    }

        //        //bookvm = item;

        //}


        private void CloseModal()
        {
            showModal = false;
            showModalcompleted = false;
        }
        public void Back()
        {
            var PropertyId = EncodeAndDecode.EncodeTo64(Convert.ToString(PROPERTY_ID));
            NavigationManager.NavigateTo($"/Dashboard/{PropertyId}");
        }

        #region image

        IBrowserFile selectedFile;
        string PreviewImage = null;

        async Task OnImageSelected(InputFileChangeEventArgs e)
        {
            selectedFile = e.File;

            // Validation
            if (!selectedFile.ContentType.StartsWith("image/"))
            {
                ToastService.ShowError("Only image allowed");
                return;
            }

            if (selectedFile.Size > 5 * 1024 * 1024)
            {
                ToastService.ShowError("Max 5MB allowed");
                return;
            }

            using var stream = selectedFile.OpenReadStream(5 * 1024 * 1024);
            using var ms = new MemoryStream();
            await stream.CopyToAsync(ms);

            PreviewImage =
                $"data:{selectedFile.ContentType};base64,{Convert.ToBase64String(ms.ToArray())}";
        }

        #endregion

        #region left popup
        public async Task OpenCheckout(int BookingId)
        {
            BookId = BookingId;
            showModal = false;
            showConfirmPopup = true;
           
        }
         public async Task ConfirmCheckout(int BookingId)
        {
            showModal = false;
            showConfirmPopup = false;
            await BOOKING_MASTER_BYID(1,BookingId);
            await HandleSumbit(22, BookingId);
        }
        public void CloseConfirmPopup()
        {
            showConfirmPopup = false;
        }
        #endregion

        #region OTP

        string otp1 = "", otp2 = "", otp3 = "", otp4 = "", otp5 = "", otp6 = "";


        ElementReference otpBox1;
        ElementReference otpBox2;
        ElementReference otpBox3;
        ElementReference otpBox4;
        ElementReference otpBox5;
        ElementReference otpBox6;


        private async Task Input(ChangeEventArgs e, int pos)
        {
            string val = e.Value?.ToString() ?? "";

            // 🔥 remove letters + special characters
            val = new string(val.Where(char.IsDigit).ToArray());

            // 🔥 allow only 1 digit
            if (val.Length > 1)
                val = val.Substring(0, 1);

            // 🔥 assign cleaned value
            switch (pos)
            {
                case 1: otp1 = val; break;
                case 2: otp2 = val; break;
                case 3: otp3 = val; break;
                case 4: otp4 = val; break;
                case 5: otp5 = val; break;
                case 6: otp6 = val; break;
            }

            await InvokeAsync(StateHasChanged);

            // 🔥 move forward only if valid number
            if (!string.IsNullOrEmpty(val))
            {
                if (pos == 1) await otpBox2.FocusAsync();
                else if (pos == 2) await otpBox3.FocusAsync();
                else if (pos == 3) await otpBox4.FocusAsync();
                else if (pos == 4) await otpBox5.FocusAsync();
                else if (pos == 5) await otpBox6.FocusAsync();
            }
        }

        private async Task KeyDown(KeyboardEventArgs e, int pos)
        {
            if (e.Key == "Backspace")
            {
                switch (pos)
                {
                    case 1:
                        if (!string.IsNullOrEmpty(otp1))
                            otp1 = "";
                        break;

                    case 2:
                        if (!string.IsNullOrEmpty(otp2))
                            otp2 = "";
                        else
                            await otpBox1.FocusAsync();
                        break;

                    case 3:
                        if (!string.IsNullOrEmpty(otp3))
                            otp3 = "";
                        else
                            await otpBox2.FocusAsync();
                        break;

                    case 4:
                        if (!string.IsNullOrEmpty(otp4))
                            otp4 = "";
                        else
                            await otpBox3.FocusAsync();
                        break;

                    case 5:
                        if (!string.IsNullOrEmpty(otp5))
                            otp5 = "";
                        else
                            await otpBox4.FocusAsync();
                        break;

                    case 6:
                        if (!string.IsNullOrEmpty(otp6))
                            otp6 = "";
                        else
                            await otpBox5.FocusAsync();
                        break;
                }

                await InvokeAsync(StateHasChanged);
            }
        }

      


        #endregion

    }
}
