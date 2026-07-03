using Blazored.LocalStorage;
using Blazored.Toast.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.JSInterop;
using Partner_app.Services;
using Partner_app.Services.Common;
using Partner_app.Services.StayIn;
using Partner_app.Utilities;
using Partner_app.ViewModels.Common;
using Partner_app.ViewModels.Food;
using Partner_app.ViewModels.Stay;
using System;
using System.Reflection;

namespace Partner_app.Pages.Partner.Profile
{
    public partial class BusinessDetails
    {
        PropertyMasterViewModels PropertyMasterVM = new PropertyMasterViewModels();
        public List<PropertyMasterViewModels> propertyMasterViewModels = new List<PropertyMasterViewModels>();
        List<objAmenity_MappingViewModels> AmenityListSaved = new List<objAmenity_MappingViewModels>();
        List<objRoomType> ShareTypeListSaved = new List<objRoomType>();
        PropertyTypeMasterViewModels PropertyTypeMasterViewM = new PropertyTypeMasterViewModels();
        BankDetailsViewModels bankdetailvm = new BankDetailsViewModels();
        UserMasterViewModels UserVM = new UserMasterViewModels();
        public List<UserMasterViewModels> GridData = new List<UserMasterViewModels>();
        [Inject] ILocalStorageService localStorage { get; set; }
        [Inject] IPropertyMasterServices PropertyMasterServices { get; set; }
        [Inject] IPropertyTypeMasterServices PropertyTypeMasterServices { get; set; }
        [Inject] IBankDetaiServices BankDetailsServices { get; set; }
        [Inject] ILoginServices LoginServices { get; set; }
        [Inject] IImageServices ImageServices { get; set; }
        [Inject] public IToastService ToastService { get; set; }
        [Inject] IAmenityMappingServices AmenityMappingServices { get; set; }
        [Inject] IShareTypeServices ShareTypeServices { get; set; }
        [Inject] public NavigationManager NavigationManager { get; set; }
        [Inject] IJSRuntime JS { get; set; }
        bool isUserEdit = false;
        bool isRestaurantEdit = false;
        bool isLocationEdit = false;
        bool isBankEdit = false;
        bool isTimingEdit = false;
        const int MaxImages = 9;
        public int USER_ID;
        public int PropertyId { get; set; }

        protected override async Task OnInitializedAsync()
        {
            var token = await localStorage.GetItemAsync<string>("Lampose.Stay.partner_token");
            USER_ID = JwtHelper.GetUserId(token);
            PropertyId = JwtHelper.GetPropertyId(token);


            await Task.WhenAll(GetUser_ById(USER_ID), GET_Property_Master_BYID(USER_ID));
            await GetImages_ByPropertyId(PropertyId);
            //await GetUser_ById(USER_ID);

            //await GET_RESTAURANT_Master_BYID(USER_ID);
            await Task.WhenAll(LoadSavedAmenities(), LoadSavedShareType());
        }



        public async Task GET_Property_Master_BYID(int USER_ID)
        {

            var result = await PropertyMasterServices.GetProperty_MasterById(PropertyId);
            if (result != null)
            {
                PropertyMasterVM = result;
            }
            var result1 = await BankDetailsServices.BANK_DETAILS_BYID_USER(USER_ID);
            if (result1 != null)
            {
                bankdetailvm = result1;
            }

            StateHasChanged();
        }
        private async Task LoadSavedAmenities()
        {
            var result =
                await AmenityMappingServices
                .GetListOf_AMENITYMAPPING(PropertyMasterVM.PROPERTY_ID);

            if (result != null)
            {
                AmenityListSaved = result.Select(x => new objAmenity_MappingViewModels
                {
                    AMENITY_MAPPING_ID = x.AMENITY_MAPPING_ID,
                    PROPERTY_ID = PropertyMasterVM.PROPERTY_ID,
                    AMENITY_ID = x.AMENITY_ID,
                    IS_AVAILABLE = x.IS_AVAILABLE,
                    IS_PAID = x.IS_PAID,
                    AMENITY_COST = x.AMENITY_COST
                }).ToList();
            }
        }
        private async Task LoadSavedShareType()
        {
            var result =
                await ShareTypeServices
                .GetLIST_ROOM_SHARING_TYPE(PropertyMasterVM.PROPERTY_ID);

            if (result != null)
            {
                ShareTypeListSaved = result.Select(x => new objRoomType
                {
                    ROOM_SHARING_TYPE_ID = x.ROOM_SHARING_TYPE_ID,
                    PROPERTY_ID = x.PROPERTY_ID,
                    ROOM_TYPE_ID = x.ROOM_TYPE_ID,
                    SHARING_COST = x.SHARING_COST
                }).ToList();
            }
        }

        public async Task GetUser_ById(int USER_ID)
        {

            var result = await LoginServices.GetUser_ById(USER_ID);
            if (result != null)
            {
                UserVM = result;
            }

        }



        #region SaveUser
        public async Task HandleSumbit()
        {

            var UserForm = new UserMasterViewModels
            {
                UserID = USER_ID,
                User_Type_Id = UserVM.User_Type_Id,
                FirstName = UserVM.FirstName ?? "",
                LastName = UserVM.LastName ?? "",
                PhoneNumber = UserVM.PhoneNumber,
                Email = UserVM.Email,
                //DateOfBirth = UserVM.DateOfBirth,
                DateOfBirth = DateTime.Today,
                UserName = UserVM.UserName,
                Password = UserVM.Password,
                ProfileImage = UserVM.ProfileImage ?? "",
                Gender = UserVM.Gender ?? "",
                LoginTime = UserVM.LoginTime,
                IsEmailVerified = UserVM.IsEmailVerified,
                IsPhoneVerified = UserVM.IsPhoneVerified,

            };
            var result = await LoginServices.AddUpdateUser_MASTER(UserForm);
            isUserEdit = false;

            StateHasChanged();
        }
        #endregion

        #region save Restaurant
     
        public async Task SaveRestaurant()
        {
            PropertyMasterVM.USER_ID = USER_ID;

            var result = await PropertyMasterServices.ADDUPDATE_PROPERTYMASTER(PropertyMasterVM, AmenityListSaved, ShareTypeListSaved);

            isRestaurantEdit = false;
            isTimingEdit = false;

            StateHasChanged();
        }
        #endregion

        #region save bankdetails
        public async Task SaveBankDetails()
        {
            bankdetailvm.USER_ID = USER_ID;

            var result = await BankDetailsServices.ADDUPDATE_BANKDETAILS(bankdetailvm);

            isBankEdit = false;
            StateHasChanged();
        }
        #endregion





        public void EnableEdit(string section)
        {
            isUserEdit = false;
            isRestaurantEdit = false;
            isBankEdit = false;
            isTimingEdit = false;
            switch (section)
            {
                case "user":
                    isUserEdit = true;
                    break;

                case "restaurant":
                    isRestaurantEdit = true;
                    break;

                case "bank":
                    isBankEdit = true;
                    break;

                case "timing":
                    isTimingEdit = true;
                    break;
                case "BackToProfile":
                    NavigationManager.NavigateTo($"/Profile_Home");
                    break;
                case "location":
                    isLocationEdit = true;
                    break;
            }
        }

        #region Image
        [Inject] IFirebaseStorageService FirebaseStorageService { get; set; }

        async Task OnMultipleImagesSelected(InputFileChangeEventArgs e)
        {
            var files = e.GetMultipleFiles();

            foreach (var file in files)
            {
                if (ImageList.Count >= MaxImages)
                {
                    ToastService.ShowError("Maximum 9 images allowed");
                    break;
                }

                if (!file.ContentType.StartsWith("image/"))
                {
                    ToastService.ShowError("Only image files allowed");
                    continue;
                }

                if (file.Size > 5 * 1024 * 1024)
                {
                    ToastService.ShowError("Max 5MB allowed");
                    continue;
                }

                var firebaseUrl = await FirebaseStorageService.UploadImageAsync(file);

                if (string.IsNullOrEmpty(firebaseUrl))
                {
                    ToastService.ShowError("Image upload failed");
                    continue;
                }

                ImageList.Add(new objImageMasterViewModels
                {
                    IMAGE_ID = 0,
                    PROPERTY_ID = PropertyMasterVM.PROPERTY_ID,
                    IMAGE_URL = firebaseUrl,
                    IsPreview = true
                });
            }
            await SaveImages();
            StateHasChanged();
        }

        List<objImageMasterViewModels> ImageList = new();
        public async Task GetImages_ByPropertyId(int PROPERTY_ID)
        {
            var result = await ImageServices.GETLIST_IMAGES_MASTER(PROPERTY_ID);

            ImageList.Clear();

            if (result != null && result.Count > 0)
            {
                foreach (var img in result.Take(MaxImages))
                {
                    ImageList.Add(new objImageMasterViewModels
                    {
                        IMAGE_ID = img.IMAGE_ID,
                        PROPERTY_ID = img.PROPERTY_ID,
                        IMAGE_URL = img.IMAGE_URL,
                        IsPreview = false
                    });
                }
            }

            StateHasChanged();
        }

        public async Task RemoveImage(objImageMasterViewModels image)
        {
            if (image == null)
                return;

            if (!image.IsPreview && image.IMAGE_ID > 0)
            {
                await ImageServices.IMAGES_MASTER_DELETE(image.IMAGE_ID, USER_ID);
            }
            ImageList.Remove(image);

            StateHasChanged();
        }
        public async Task SaveImages()
        {
           
            if (ImageList == null || ImageList.Count == 0)
            {
                ToastService.ShowWarning("No images to save");
                return;
            }

            try
            {
                foreach (var img in ImageList)
                {
                    img.PROPERTY_ID = PropertyMasterVM.PROPERTY_ID;

                    if (img.IsPreview)
                    {
                        img.IMAGE_ID = 0;
                    }
                }
                var result = await ImageServices.ADDUPDATE_IMAGES_MASTER(USER_ID, ImageList);

                if (result)
                {
                    foreach (var img in ImageList)
                    {
                        img.IsPreview = false;
                    }
                    await GetImages_ByPropertyId(PropertyMasterVM.PROPERTY_ID);
                }
                else
                {
                    ToastService.ShowError("Failed to save images");
                }
            }
            catch (Exception ex)
            {
                ToastService.ShowError("Something went wrong");
                Console.WriteLine(ex.Message);
            }
          
        }
        #endregion

        #region Location
        DotNetObjectReference<Basic_Information> objRef;
        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                var dotNetRef = DotNetObjectReference.Create(this);

                await JS.InvokeVoidAsync("setDotNetHelper", dotNetRef);
                await JS.InvokeVoidAsync("initMap");
            }
        }

        async Task CallLocation()
        {
            await JS.InvokeVoidAsync("getCurrentLocation");
        }

        public class LocationDto
        {
            public string city { get; set; }
            public string state { get; set; }
            public string pincode { get; set; }
            public string address { get; set; }
            public double lat { get; set; }
            public double lng { get; set; }
        }

        [JSInvokable]
        public Task SetLocationData(LocationDto data)
        {
            PropertyMasterVM.CITY = data.city;
            PropertyMasterVM.STATE = data.state;
            PropertyMasterVM.PINCODE = data.pincode;
            PropertyMasterVM.ADDRESS = data.address;
            PropertyMasterVM.LATITUDE = (decimal)data.lat;
            PropertyMasterVM.LONGITUDE = (decimal)data.lng;

            StateHasChanged();
            return Task.CompletedTask;
        }



        #endregion
    }
}