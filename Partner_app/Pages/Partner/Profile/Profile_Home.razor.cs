using Blazored.LocalStorage;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Partner_app.Services;
using Partner_app.Services.Common;
using Partner_app.Services.StayIn;
using Partner_app.Utilities;
using Partner_app.ViewModels.Common;
using System.Security.Permissions;
using static System.Net.Mime.MediaTypeNames;

namespace Partner_app.Pages.Partner.Profile
{
    public partial class Profile_Home
    {
        UserMasterViewModels userMasterViewModels = new UserMasterViewModels();

        [Inject] ILocalStorageService localStorage { get; set; }
        [Inject] ILoginServices LoginServices { get; set; }
        [Inject] NavigationManager NavigationManager { get; set; }
        [Inject] IPropertyMasterServices PropertyMasterServices { get; set; }
        public int USER_ID;
        public int PropertyId { get; set; }
        protected override async Task OnInitializedAsync()
        {
            var token = await localStorage.GetItemAsync<string>("Lampose.Stay.partner_token");
            USER_ID = JwtHelper.GetUserId(token);
            PropertyId = JwtHelper.GetPropertyId(token);
            await GetUser_ById(USER_ID);

        }
        //private async Task Logout()
        //{
        //    await localStorage.ClearAsync();
        //    NavigationManager.NavigateTo("/GetStarted", true);
        //}


        private async Task Logout()
        {
            await localStorage.RemoveItemAsync("Lampose.Stay.partner_token");
            await localStorage.RemoveItemAsync("PropertyTypeId");

            NavigationManager.NavigateTo("/");
        }

        #region ImageUpload

        IBrowserFile selectedImageFile;
       string PreviewImageUrl = null; 
        [Inject] IFirebaseStorageService FirebaseStorageService { get; set; }


        

        async Task OnImageSelected(InputFileChangeEventArgs e)
        {
            selectedImageFile = e.File;

            using var stream = selectedImageFile.OpenReadStream(5 * 1024 * 1024);
            using var ms = new MemoryStream();
            await stream.CopyToAsync(ms);

            PreviewImageUrl =
                $"data:{selectedImageFile.ContentType};base64,{Convert.ToBase64String(ms.ToArray())}";

            await HandleSumbit();


        }

        #endregion

        public async Task HandleSumbit()
        {
            userMasterViewModels.UserID = USER_ID;
            userMasterViewModels.DateOfBirth = DateTime.Now;
            userMasterViewModels.LoginTime = DateTime.Now;


            if (selectedImageFile != null)
            {
                userMasterViewModels.ProfileImage =
                    await FirebaseStorageService
                        .UploadImageAsync(selectedImageFile);
            }

            var result = await LoginServices.AddUpdateUser_MASTER(userMasterViewModels);

            StateHasChanged();
        }

        public async Task GetUser_ById(int USER_ID)
        {

            var result = await LoginServices.GetUser_ById(USER_ID);
            if (result != null)
            {
                userMasterViewModels = result;
            }

        }

        public async Task BackToDashboard()
        {
            var propertyId = EncodeAndDecode.EncodeTo64(Convert.ToString(PropertyId));
            NavigationManager.NavigateTo($"/Dashboard/{propertyId}");

        }
    }
}
