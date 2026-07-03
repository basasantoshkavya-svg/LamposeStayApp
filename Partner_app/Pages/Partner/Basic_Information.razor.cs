using Blazored.LocalStorage;
using Blazored.Toast.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components.Web.Virtualization;
using Microsoft.JSInterop;
using Partner_app.Pages.Partner.Profile;
using Partner_app.Services;
using Partner_app.Services.Common;
using Partner_app.Services.StayIn;
using Partner_app.Utilities;
using Partner_app.ViewModels.Common;
using Partner_app.ViewModels.Food;
using Partner_app.ViewModels.Stay;
using System;
using Microsoft.JSInterop;
namespace Partner_app.Pages.Partner
{
    public partial class Basic_Information
    {
        ImageMasterViewModels ImageMasterViewModels = new ImageMasterViewModels();
        PropertyMasterViewModels PropertyMasterVM = new PropertyMasterViewModels();
        Amenity_MappingViewModels Amenity_MappingVM = new Amenity_MappingViewModels();
        public List<AmenityMasterViewModels> AmenityList = new List<AmenityMasterViewModels>();
        public List<ShareTypeViewModels> ShareTypeList = new List<ShareTypeViewModels>();
        public List<MFViewModels> HostalTypeList = new List<MFViewModels>();
        UserMasterViewModels UserVM = new UserMasterViewModels();
        [Inject] ILoginServices LoginServices { get; set; }
        [Inject] public NavigationManager NavigationManager { get; set; }
        [Inject] public IToastService ToastService { get; set; }
        [Inject] ILocalStorageService localStorage { get; set; }
        [Inject] IAmenityMappingServices AmenityMappingServices { get; set; }
        [Inject] IShareTypeServices ShareTypeServices { get; set; }
        [Inject] IPropertyMasterServices PropertyMasterServices { get; set; }
        [Inject] IImageServices ImageServices { get; set; }
        [Inject] IJSRuntime JS { get; set; }
        [Parameter] public string paraid { get; set; }
        [Parameter] public string RTypeId { get; set; }

        public bool ShowAmenityError = false;
        public bool ShowRoomTypeError = false;
        public bool ShowRoomCostError = false;
        public bool ShowImageError = false;
        public bool ShowLocationError = false;
        public bool ShowWhatsAppError = false;
        public bool ShowGenderTypeError = false;
        public int Id { get; set; }
        public int RestypeId { get; set; }
        public int USER_ID;
        public bool OtpSuccessPopUp { get; set; }
        const int MaxImages = 9;
        protected override async Task OnInitializedAsync()
        {
            var token = await localStorage.GetItemAsync<string>("Lampose.Stay.partner_token");
            USER_ID = JwtHelper.GetUserId(token);
            Id = Convert.ToInt32(EncodeAndDecode.DecodeFrom64(paraid));
            RestypeId = Convert.ToInt32(EncodeAndDecode.DecodeFrom64(RTypeId));

            //await Task.WhenAll (GetProperty_ById(USER_ID, RestypeId),GetUser_ById(USER_ID));
            //if (PropertyMasterVM.PROPERTY_ID > 0)
            //{
            //    await GetImages_ByPropertyId(PropertyMasterVM.PROPERTY_ID);
            //}
            await GetProperty_ById(USER_ID, RestypeId);
            IsWhatsAppNum = !string.IsNullOrEmpty(PropertyMasterVM.WhatsApp_Number);
            if (PropertyMasterVM.PROPERTY_ID > 0)
            {
                await GetImages_ByPropertyId(PropertyMasterVM.PROPERTY_ID);
            }

            await GetUser_ById(USER_ID);

            await LIST_AD_ST_ROOM_TYPE_MASTER();
            await GetAmenityList();
            await LoadSavedAmenities();
            await LoadSavedShareType();
            await MF_HOSTELTYPE_MASTERList();
            //await Task.WhenAll(LIST_AD_ST_ROOM_TYPE_MASTER(), GetAmenityList(), LoadSavedAmenities(), LoadSavedShareType(), MF_HOSTELTYPE_MASTERList());
           

        }

        #region List
        public async Task GetAmenityList()
        {
            var result = await AmenityMappingServices.GetListOf_AmenityMaster();
            if (result != null)
            {
                foreach (var item in result)
                {

                    AmenityList.Add(new AmenityMasterViewModels()
                    {
                        AMENITY_ID = item.AMENITY_ID,
                        AMENITY_NAME = item.AMENITY_NAME,
                        AMENITY_ICON = item.AMENITY_ICON,

                    });
                }
            }
        }

        public async Task MF_HOSTELTYPE_MASTERList()
        {
            var result = await PropertyMasterServices.MF_HOSTELTYPE_MASTERList();
            if (result != null)
            {
                foreach (var item in result)
                {

                    HostalTypeList.Add(new MFViewModels()
                    {
                        MfId = item.MfId,
                        ParameterValue = item.ParameterValue

                    });
                }
            }
        }

        private async Task LoadSavedAmenities()
        {
            var savedList = await AmenityMappingServices.GetListOf_AMENITYMAPPING(PropertyMasterVM.PROPERTY_ID);

            if (savedList == null)
                return;

            foreach (var amenity in AmenityList)
            {
                amenity.IsSelected =
                    savedList.Any(x =>
                        x.AMENITY_ID == amenity.AMENITY_ID);
            }

            StateHasChanged();
        }

        private async Task LoadSavedShareType()
        {
            var savedList =
                await ShareTypeServices
                .GetLIST_ROOM_SHARING_TYPE(
                    PropertyMasterVM.PROPERTY_ID);

            if (savedList == null || savedList.Count == 0)
                return;

            foreach (var item in ShareTypeList)
            {
                // Find saved row
                var saved = savedList
                    .FirstOrDefault(x =>
                        x.ROOM_TYPE_ID ==
                        item.ROOM_TYPE_ID);

                if (saved != null)
                {
                    item.IsSelected = true;

                    // ⭐ MAP COST FROM DB → UI
                    item.Cost = saved.SHARING_COST;
                }
            }

            StateHasChanged();
        }
      
        public async Task LIST_AD_ST_ROOM_TYPE_MASTER()
        {
            var result = await ShareTypeServices.LIST_AD_ST_ROOM_TYPE_MASTER();
            if (result != null)
            {
                foreach (var item in result)
                {
                    ShareTypeList.Add(new ShareTypeViewModels()
                    {
                        ROOM_TYPE_ID = item.ROOM_TYPE_ID,
                        SHARING_TYPE = item.SHARING_TYPE,
                        DESCRIPTION = item.DESCRIPTION,
                        USER_ID = item.USER_ID,

                    });
                }
            }
        }

        #endregion

        public async Task GetUser_ById(int USER_ID)
        {

            var result = await LoginServices.GetUser_ById(USER_ID);
            if (result != null)
            {
                UserVM.UserID = result.UserID;
                UserVM.PhoneNumber = result.PhoneNumber;
            }

        }

        #region Save
        int? SelectedTypeId = null;

        public async Task PropertyHandleSumbit()
        {

            // RESET ERRORS
            ShowAmenityError = false;
            ShowRoomTypeError = false;
            ShowRoomCostError = false;
            ShowImageError = false;
            ShowLocationError = false;
            ShowWhatsAppError = false;

            if (string.IsNullOrEmpty(PropertyMasterVM.ADDRESS_LINE1) ||
   string.IsNullOrEmpty(PropertyMasterVM.CITY) ||
   string.IsNullOrEmpty(PropertyMasterVM.STATE) ||
   string.IsNullOrEmpty(PropertyMasterVM.PINCODE))
            {
                ShowLocationError = true;
                return;
            }
            if (IsWhatsAppNum && string.IsNullOrEmpty(PropertyMasterVM.WhatsApp_Number))
            {
                ShowWhatsAppError = true;
                return;
            }
            if (!AmenityList.Any(x => x.IsSelected))
            {
                ShowAmenityError = true;
                return;
            }
            if (!ShareTypeList.Any(x => x.IsSelected))
            {
                ShowRoomTypeError = true;
                return;
            }

            if (ShareTypeList.Any(x => x.IsSelected && (x.Cost == null || x.Cost <= 0)))
            {
                ShowRoomCostError = true;
                return;
            }
            if (PropertyMasterVM.GENDER_TYPE == 0)
            {
                ShowGenderTypeError = true;
                return;
            }
            if (ImageList == null || ImageList.Count == 0)
            {
                ShowImageError = true;
                return;
            }
           

          
            PropertyMasterVM.USER_ID = USER_ID;
            PropertyMasterVM.PROPERTY_TYPE_ID = RestypeId;
            PropertyMasterVM.GROUP_ID = Id;
            PropertyMasterVM.ACTIVE = 1;

            var Ameties = AmenityList.Where(x => x.IsSelected).Select(x => new objAmenity_MappingViewModels
            {
                AMENITY_MAPPING_ID = PropertyMasterVM.AMENITY_MAPPING_ID,
                PROPERTY_ID = PropertyMasterVM.PROPERTY_ID,
                AMENITY_ID = x.AMENITY_ID,
                IS_AVAILABLE = PropertyMasterVM.IS_AVAILABLE,
                IS_PAID = PropertyMasterVM.IS_PAID,
                AMENITY_COST = 0
            }).ToList();

            
            var ShareType = ShareTypeList.Where(x => x.IsSelected).Select(x => new objRoomType
            {
                ROOM_SHARING_TYPE_ID = PropertyMasterVM.ROOM_SHARING_TYPE_ID,
                PROPERTY_ID = PropertyMasterVM.PROPERTY_ID,
                ROOM_TYPE_ID = x.ROOM_TYPE_ID,
                SHARING_COST = x.Cost ?? 0
            }).ToList();
            var result = await PropertyMasterServices.ADDUPDATE_PROPERTYMASTER(PropertyMasterVM, Ameties, ShareType);

            UserVM.UserName = PropertyMasterVM.OWNER_NAME;
            UserVM.Email = PropertyMasterVM.EMAIL;
            UserVM.DateOfBirth = DateTime.Now;
            UserVM.LoginTime = DateTime.Now;
            var result1 = await LoginServices.AddUpdateUser_MASTER(UserVM);
            foreach (var img in ImageList)
            {
                img.PROPERTY_ID = PropertyMasterVM.PROPERTY_ID;
            }

            //if (ImageList.Count > 0)
            //{
            //    await ImageServices.ADDUPDATE_IMAGES_MASTER(USER_ID, ImageList);
            //}
            await Back();
            await localStorage.SetItemAsync("PropertyTypeId", RestypeId);
        }


        #endregion


        #region edit
     

        public async Task GetProperty_ById(int USER_ID, int PROPERTY_TYPE_ID)
        {

            var result = await PropertyMasterServices.GetProperty_ById(USER_ID, PROPERTY_TYPE_ID);
            if (result != null)
            {
                PropertyMasterVM = result;
               
            }

            StateHasChanged();
        }

        #endregion

        public async Task GoTopartnerdoc()
        {

            var paraId = EncodeAndDecode.EncodeTo64(Convert.ToString(Id));
            var RTypeId = EncodeAndDecode.EncodeTo64(Convert.ToString(RestypeId));
            NavigationManager.NavigateTo($"/Basic_Information/{paraId}/{RTypeId}");
        }

        public async Task Back()
        {

            var GrpId = EncodeAndDecode.EncodeTo64(Convert.ToString(Id));
            var RestoTypeId = EncodeAndDecode.EncodeTo64(Convert.ToString(RestypeId));
            NavigationManager.NavigateTo($"/DocumentTracking/{GrpId}/{RestoTypeId}");
        }




        #region WhatsApp

        public bool IsWhatsAppNum { get; set; }


        void SameWhatsAppSelected(ChangeEventArgs e)
        {
            var para = e.Value?.ToString();

            if (para == "Same")
            {
                IsWhatsAppNum = false;

                if (String.IsNullOrEmpty(tempPhoneNumber))
                {
                    tempPhoneNumber = PropertyMasterVM.WhatsApp_Number;

                }
                PropertyMasterVM.WhatsApp_Number = PropertyMasterVM.PHONE_NUMBER;



            }
        }
        #endregion
        public string tempPhoneNumber { get; set; }
        void DifferentWhatsAppSelected(ChangeEventArgs e)
        {

            ShowWhatsAppError = false;
            IsWhatsAppNum = true;
            if (!String.IsNullOrEmpty(tempPhoneNumber))
            {

                PropertyMasterVM.WhatsApp_Number = tempPhoneNumber;


            }

        }



        public void OnHostalSelect(int id)
        {
            PropertyMasterVM.GENDER_TYPE = id;
            ShowGenderTypeError = false;
        }


        //public async Task GoToLocation()
        //{
        //    NavigationManager.NavigateTo("/Locations");

        //    @onclick = "GoToLocation"
        //}

        public async Task OnclickMess(ChangeEventArgs e)
        {
            bool isChecked = (bool)e.Value;
            if(isChecked == true)
            {
                PropertyMasterVM.is_mess = 1;
            }
            else
            {
                PropertyMasterVM.is_mess = 0;
                PropertyMasterVM.mess_price = 0;
            }
           
        }

        //#region MultipleImages
        //[Inject] IFirebaseStorageService FirebaseStorageService { get; set; }
        //List<objImageMasterViewModels> ImageList = new();
        //List<string> PreviewImages = new();

        //const int MaxImages = 9;

        //async Task OnMultipleImagesSelected(InputFileChangeEventArgs e)
        //{
        //    var files = e.GetMultipleFiles();

        //    foreach (var file in files)
        //    {
        //        if (PreviewImages.Count >= MaxImages)
        //        {
        //            ToastService.ShowError("Maximum 9 images allowed");
        //            break;
        //        }

        //        using var stream = file.OpenReadStream(5 * 1024 * 1024);
        //        using var ms = new MemoryStream();
        //        await stream.CopyToAsync(ms);

        //        var base64 = Convert.ToBase64String(ms.ToArray());

        //        PreviewImages.Add($"data:{file.ContentType};base64,{base64}");

        //        var firebaseUrl = await FirebaseStorageService.UploadImageAsync(file);

        //        ImageList.Add(new objImageMasterViewModels
        //        {
        //            IMAGE_ID = 0,
        //            PROPERTY_ID = PropertyMasterVM.PROPERTY_ID,
        //            IMAGE_URL = firebaseUrl
        //        });
        //    }
        //}

        //public async Task RemoveImage(int index)
        //{
        //    if (ImageList.Count == 0)
        //        return;

        //    // 🔥 FIX INDEX ISSUE
        //    if (index >= ImageList.Count)
        //    {
        //        index = ImageList.Count - 1;
        //    }

        //    var image = ImageList[index];

        //    if (image.IMAGE_ID > 0)
        //    {
        //        await ImageServices.IMAGES_MASTER_DELETE(image.IMAGE_ID, USER_ID);
        //    }

        //    await GetImages_ByPropertyId(PropertyMasterVM.PROPERTY_ID);

        //    StateHasChanged();
        //}

        //public async Task GetImages_ByPropertyId(int PROPERTY_ID)
        //{
        //    var result = await ImageServices.GETLIST_IMAGES_MASTER(PROPERTY_ID);

        //    PreviewImages.Clear();
        //    ImageList.Clear();

        //    if (result != null && result.Count > 0)
        //    {
        //        foreach (var img in result.Take(MaxImages))
        //        {
        //            PreviewImages.Add(img.IMAGE_URL);

        //            ImageList.Add(new objImageMasterViewModels
        //            {
        //                IMAGE_ID = img.IMAGE_ID,
        //                PROPERTY_ID = img.PROPERTY_ID,
        //                IMAGE_URL = img.IMAGE_URL
        //            });
        //        }
        //    }

        //    StateHasChanged();
        //}

        ////public async Task GetImages_ByPropertyId(int PROPERTY_ID)
        ////{
        ////    var result = await ImageServices.GETLIST_IMAGES_MASTER(PROPERTY_ID);

        ////    if (result != null && result.Count > 0)
        ////    {
        ////        PreviewImages.Clear();
        ////        ImageList.Clear();

        ////        var images = result.Take(MaxImages).ToList();

        ////        foreach (var img in images)
        ////        {
        ////            PreviewImages.Add(img.IMAGE_URL);

        ////            ImageList.Add(new objImageMasterViewModels
        ////            {
        ////                IMAGE_ID = img.IMAGE_ID,
        ////                PROPERTY_ID = img.PROPERTY_ID,
        ////                IMAGE_URL = img.IMAGE_URL
        ////            });
        ////        }

        ////        StateHasChanged();
        ////    }
        ////}

        ////public async Task GetImage_ById(int PROPERTY_ID)
        ////{

        ////    var result = await ImageServices.GET_IMAGES_MASTER_BYID(PROPERTY_ID);
        ////    if (result != null)
        ////    {
        ////        ImageMasterViewModels = result;
        ////    }

        ////}
        //#endregion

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

        //#region Location
        //DotNetObjectReference<Basic_Information> objRef;
        //protected override async Task OnAfterRenderAsync(bool firstRender)
        //{
        //    if (firstRender)
        //    {
        //        var dotNetRef = DotNetObjectReference.Create(this);

        //        await JS.InvokeVoidAsync("setDotNetHelper", dotNetRef);
        //        await JS.InvokeVoidAsync("initMap");
        //    }
        //}

        //async Task CallLocation()
        //{
        //    await JS.InvokeVoidAsync("getCurrentLocation");
        //}

        //public class LocationDto
        //{
        //    public string city { get; set; }
        //    public string state { get; set; }
        //    public string pincode { get; set; }
        //    public string address { get; set; }
        //    public double lat { get; set; }
        //    public double lng { get; set; }
        //}

        //[JSInvokable]
        //public Task SetLocationData(LocationDto data)
        //{
        //    PropertyMasterVM.CITY = data.city;
        //    PropertyMasterVM.STATE = data.state;
        //    PropertyMasterVM.PINCODE = data.pincode;
        //    PropertyMasterVM.ADDRESS = data.address;
        //    PropertyMasterVM.LATITUDE = (decimal)data.lat;
        //    PropertyMasterVM.LONGITUDE = (decimal)data.lng;

        //    StateHasChanged();
        //    return Task.CompletedTask;
        //}



        //#endregion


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

        //async Task CallLocation()
        //{
        //    try
        //    {
        //        var location = await Geolocation.GetLastKnownLocationAsync();

        //        if (location == null)
        //        {
        //            location = await Geolocation.GetLocationAsync(
        //                new GeolocationRequest(GeolocationAccuracy.High));
        //        }

        //        if (location != null)
        //        {
        //            await JS.InvokeVoidAsync("setLocationFromDotNet",
        //                location.Latitude,
        //                location.Longitude);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine(ex.Message);
        //    }
        //}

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