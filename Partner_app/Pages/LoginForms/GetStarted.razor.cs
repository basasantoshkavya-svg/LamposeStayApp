using Blazored.LocalStorage;
using Blazored.Toast.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;
using Newtonsoft.Json;
using Partner_app.Services.Common;
using Partner_app.Services.StayIn;
using Partner_app.Utilities;
using Partner_app.ViewModels.Common;
using Partner_app.ViewModels.Food;
using Partner_app.ViewModels.Stay;
using System.Net.Http;

namespace Partner_app.Pages.LoginForms
{
    public partial class GetStarted
    {
        public bool PhoneNumberDIALOG { get; set; }
        public bool OtpDIALOG { get; set; }
        public bool pageopen { get; set; }
        ReferalViewModels ReferalVm = new ReferalViewModels();
        UserMasterViewModels userMasterViewModels = new UserMasterViewModels();

        LoginViewModels loginViewModels = new LoginViewModels();
        MFViewModels MFvm = new MFViewModels();
        [Inject] public ILoginServices LoginServices { get; set; }
        [Inject] public IReferalServices ReferalServices { get; set; }
        [Inject] public NavigationManager NavigationManager { get; set; }
        [Inject] public IToastService ToastService { get; set; } = default;
        [Inject] ILocalStorageService localStorage { get; set; }
        [Inject] IJSRuntime JS { get; set; }
        ////public bool ShowReferralBlock { get; set; } = false;
        public bool ShowReferralBlock { get; set; }
        private bool IsShow { get; set; } = true;
        string otp1 = "", otp2 = "", otp3 = "", otp4 = "", otp5 = "", otp6 = "";

        [Inject] public IPropertyMasterServices PropertyMasterServices { get; set; }

        PropertyMasterViewModels PropertyMasterViewM = new();

        public int USER_ID { get; set; }

        public int PropertyId { get; set; }

        //protected override async Task OnInitializedAsync()
        //{
        //    PhoneNumberDIALOG = true;
        //    await GetUserTypeList();
        //    await JS.InvokeVoidAsync("hideLoader");
        //}

        protected override async Task OnInitializedAsync()
        {

            var token = await localStorage.GetItemAsync<string>("Lampose.Stay.partner_token");

            // NO TOKEN
            if (string.IsNullOrEmpty(token))
            {
                pageopen = true;

                PhoneNumberDIALOG = true;

                await GetUserTypeList();


                StateHasChanged();

            }
            if (!string.IsNullOrEmpty(token))
            {

                USER_ID = JwtHelper.GetUserId(token);
                PropertyId = JwtHelper.GetPropertyId(token);

                // INVALID USER
                if (USER_ID == 0)
                {
                    pageopen = true;

                    PhoneNumberDIALOG = true;

                    await GetUserTypeList();


                    StateHasChanged();

                    return;
                }
               

                    // NO PROPERTY
                    if (PropertyId == 0)
                {
                    NavigationManager.NavigateTo("/OnBoard");
                    return;
                }

                await GetProperty_MasterById(PropertyId);

                // VERIFIED / UNVERIFIED
                if (PropertyMasterViewM.PROPERTY_ID != 0)
                {
                    if (PropertyMasterViewM.IS_VERIFIED != 1)
                    {
                        var ParaGrpId = EncodeAndDecode.EncodeTo64(
                            Convert.ToString(PropertyMasterViewM.GROUP_ID));

                        var PTypeId = EncodeAndDecode.EncodeTo64(
                            Convert.ToString(PropertyMasterViewM.PROPERTY_TYPE_ID));

                        NavigationManager.NavigateTo(
                            $"/DocumentTracking/{ParaGrpId}/{PTypeId}");
                    }
                    else
                    {
                        var PropertyIdEnc = EncodeAndDecode.EncodeTo64(
                            Convert.ToString(PropertyMasterViewM.PROPERTY_ID));

                        NavigationManager.NavigateTo(
                            $"/Dashboard/{PropertyIdEnc}");
                    }
                }
                else
                {
                    NavigationManager.NavigateTo("/OnBoard");
                }
            }
        }

        public async Task GetProperty_MasterById(int PropertyId)
        {
            var result = await PropertyMasterServices.GetProperty_MasterById(PropertyId);

            if (result != null)
            {
                PropertyMasterViewM = result;
            }
            else
            {
                PropertyMasterViewM = new PropertyMasterViewModels();
            }

            StateHasChanged();
        }

        public async Task GetUserTypeList()
        {
            var result = await LoginServices.PartnerType_MASTERList();
            if (result != null && result.Any())
            {
                loginViewModels.User_Type_Id = result.First().MfId;
            }

        }

        public async Task HandleSubmit()
        {

            var result = await LoginServices.SendOTPAsync(loginViewModels.PhoneNumber);

            if (result == null || result == "FAILED" || result.StartsWith("ERROR"))
            {
                IsShow = false;
                ToastService.ShowError("Failed to send OTP");
            }
            else
            {
                // Show OTP in toast message
                ToastService.ShowSuccess($"OTP sent successfully: {result}");

                OtpDIALOG = true;
                PhoneNumberDIALOG = false;
                //var ParaId = EncodeAndDecode.EncodeTo64(Convert.ToString(loginViewModels.PhoneNumber));
                //NavigationManager.NavigateTo($"/OTP_login/{ParaId}");
            }


        }

        public async Task ReferalHandelSubmit()
        {
            try
            {
                var ReferalForm = new ReferalViewModels
                {
                    Referral_Id = 0,
                    ModuleTypeId = 1,
                    UserTypeId = 5,
                    User_Id = user,
                    ReferralCode = ReferalVm.ReferralCode
                };

                await ReferalServices.AddReferral(ReferalForm);

                StateHasChanged();
            }
            catch (Exception ex)
            {
                ToastService.ShowError(ex.Message);
            }

            StateHasChanged();
        }



        public async Task<bool> ValidateReferralCode()
        {
            var result = await LoginServices.GetUser_ById(Convert.ToInt32(ReferalVm.ReferralCode));

            if (result != null)
            {
                userMasterViewModels = result;

                if (userMasterViewModels.UserID.ToString() == ReferalVm.ReferralCode)
                {
                    return true;
                }
            }

            return false;
        }
        public int user { get; set; }
        private async Task VerifyOTP()
        {
            loginViewModels.OTP =
                $"{otp1}{otp2}{otp3}{otp4}{otp5}{otp6}";

            if (string.IsNullOrWhiteSpace(loginViewModels.OTP))
            {
                ToastService.ShowError("Please enter OTP");
                return;
            }

            if (loginViewModels.OTP.Length != 6)
            {
                ToastService.ShowError(
                    "Please enter complete 6-digit OTP");
                return;
            }

            try
            {
                var result = await LoginServices.VerifyOTPAsync(loginViewModels);

                if (result != null && !string.IsNullOrEmpty(result.Token))
                {
                    user = result.UserId;

                    var UserResult  = await ReferalServices.Get_ReferralMaster_ByUserId(user);

                    if (result != null &&
                    !string.IsNullOrEmpty(result.Token))
                    {
                        await localStorage.SetItemAsync("Lampose.Stay.partner_token", result.Token);
                        if (result.propertyId != 0)
                        {
                            if (result.propertyId != 0 && result.stayisverified != 1)
                            {
                                var ParaGrpId = EncodeAndDecode.EncodeTo64(Convert.ToString(result.propertyId));
                                var PartnerTypeId = EncodeAndDecode.EncodeTo64(Convert.ToString(result.staypropertyid));
                                NavigationManager.NavigateTo($"/DocumentTracking/{ParaGrpId}/{PartnerTypeId}");
                            }
                            else if (result.propertyId != 0 && result.stayisverified == 1)
                            {
                                var PropertyId = EncodeAndDecode.EncodeTo64(Convert.ToString(result.propertyId));
                                NavigationManager.NavigateTo($"/Dashboard/{PropertyId}");
                            }

                        }
                        else
                        {
                            NavigationManager.NavigateTo($"/OnBoard");

                        }
                        StateHasChanged();
                    }
                    else
                    {
                        ToastService.ShowError(
                            "Invalid OTP. Please try again.");
                        StateHasChanged();
                    }
                }
            }
            catch (Exception ex)
            {
                ToastService.ShowError(
                    $"Error verifying OTP: {ex.Message}");
            }
        }

        public async Task Continue()
        {
            if (!string.IsNullOrWhiteSpace(ReferalVm.ReferralCode))
            {
                var isValidReferral = await ValidateReferralCode();

                if (!isValidReferral)
                {
                    ToastService.ShowError("Invalid Referral Code");
                    return;
                }

                await ReferalHandelSubmit();
            }
        }

        //private async Task VerifyOTP()
        //{
        //    loginViewModels.OTP = $"{otp1}{otp2}{otp3}{otp4}{otp5}{otp6}";

        //    // Check if OTP is empty
        //    if (string.IsNullOrWhiteSpace(loginViewModels.OTP))
        //    {
        //        ToastService.ShowError("Please enter OTP");
        //        return;
        //    }

        //    // Check if OTP length is exactly 6
        //    if (loginViewModels.OTP.Length != 6)
        //    {
        //        ToastService.ShowError("Please enter complete 6-digit OTP");
        //        return;
        //    }

        //    try
        //    {
        //        bool result = await LoginServices.VerifyOTPAsync(loginViewModels);

        //        if (result)
        //        {

        //            OtpSuccessPopUp = true;
        //            StateHasChanged();
        //        }
        //        else
        //        {
        //            ToastService.ShowError("Invalid OTP. Please try again.");
        //            OtpSuccessPopUp = false;
        //            StateHasChanged();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ToastService.ShowError($"Error verifying OTP: {ex.Message}");
        //        OtpSuccessPopUp = false;
        //        StateHasChanged();
        //    }
        //}



        ElementReference otpBox1;
        ElementReference otpBox2;
        ElementReference otpBox3;
        ElementReference otpBox4;
        ElementReference otpBox5;
        ElementReference otpBox6;

        //private async Task Input(ChangeEventArgs e, int pos)
        //{
        //    string val = e.Value?.ToString() ?? "";

        //    // allow only 1 digit
        //    if (val.Length > 1)
        //        val = val.Substring(0, 1);

        //    // allow only numbers
        //    if (!string.IsNullOrEmpty(val) && !char.IsDigit(val[0]))
        //        val = "";

        //    // assign value
        //    switch (pos)
        //    {
        //        case 1: otp1 = val; break;
        //        case 2: otp2 = val; break;
        //        case 3: otp3 = val; break;
        //        case 4: otp4 = val; break;
        //        case 5: otp5 = val; break;
        //        case 6: otp6 = val; break;
        //    }

        //    StateHasChanged();

        //    // move forward
        //    if (!string.IsNullOrEmpty(val))
        //    {
        //        if (pos == 1) await otpBox2.FocusAsync();
        //        else if (pos == 2) await otpBox3.FocusAsync();
        //        else if (pos == 3) await otpBox4.FocusAsync();
        //        else if (pos == 4) await otpBox5.FocusAsync();
        //        else if (pos == 5) await otpBox6.FocusAsync();
        //    }
        //}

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

        //private async Task KeyDown(KeyboardEventArgs e, int pos)
        //{
        //    if (e.Key == "Backspace")
        //    {
        //        if (pos == 2 && string.IsNullOrEmpty(otp2)) await otpBox1.FocusAsync();
        //        else if (pos == 3 && string.IsNullOrEmpty(otp3)) await otpBox2.FocusAsync();
        //        else if (pos == 4 && string.IsNullOrEmpty(otp4)) await otpBox3.FocusAsync();
        //        else if (pos == 5 && string.IsNullOrEmpty(otp5)) await otpBox4.FocusAsync();
        //        else if (pos == 6 && string.IsNullOrEmpty(otp6)) await otpBox5.FocusAsync();
        //    }
        //}




        public async Task OTPHandleSubmit()
        {
            try
            {
                // Clear existing OTP inputs
                otp1 = otp2 = otp3 = otp4 = otp5 = otp6 = "";
                StateHasChanged();

                var result = await LoginServices.SendOTPAsync(loginViewModels.PhoneNumber);

                if (string.IsNullOrEmpty(result) || result == "FAILED" || result.StartsWith("ERROR"))
                {
                    ToastService.ShowError("Failed to resend OTP. Please try again.");
                }
                else
                {
                    // Show OTP in toast message
                    //ToastService.ShowSuccess($"OTP resent successfully: {result}");

                    ToastService.ShowSuccess($"OTP sent successfully: {result}", settings =>
                    {
                        settings.Timeout = 20;
                        settings.ShowProgressBar = true;
                    });
                }
            }
            catch (Exception ex)
            {
                ToastService.ShowError($"Error: {ex.Message}");
            }
        }


    }
}
