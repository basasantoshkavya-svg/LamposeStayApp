using Blazored.LocalStorage;
using Microsoft.AspNetCore.Components;
using Partner_app.Services;
using Partner_app.Services.StayIn;
using Partner_app.Utilities;
using Partner_app.ViewModels.Food;
using Partner_app.ViewModels.Stay;

namespace Partner_app.Pages.Partner
{
    public partial class DocumentTracking
    {
        [Parameter] public string ParaGrpId { get; set; }
        [Parameter] public string PartnerTypeId { get; set; }
        public int GrpId { get; set; }
        public int PTypeId { get; set; }
        public int USER_ID;

        PropertyMasterViewModels propertyMasterView = new PropertyMasterViewModels();

        List<objAmenity_MappingViewModels> AmenityListSaved = new List<objAmenity_MappingViewModels>();
        List<objRoomType> ShareTypeListSaved = new List<objRoomType>();
        BankDetailsViewModels bankdetailvm = new BankDetailsViewModels();
        [Inject] IPropertyMasterServices PropertyMasterServices { get; set; }
        [Inject] IBankDetaiServices BankDetaiServices { get; set; }
        [Inject] ILocalStorageService localStorage { get; set; }
        [Inject] public NavigationManager NavigationManager { get; set; }
        [Inject] IAmenityMappingServices AmenityMappingServices { get; set; }
        [Inject] IShareTypeServices ShareTypeServices { get; set; }

        public bool IsLoading = true;
        protected override async Task OnInitializedAsync()
        {

            var token = await localStorage.GetItemAsync<string>("Lampose.Stay.partner_token");
            USER_ID = JwtHelper.GetUserId(token);
            GrpId = Convert.ToInt32(EncodeAndDecode.DecodeFrom64(ParaGrpId));
            PTypeId = Convert.ToInt32(EncodeAndDecode.DecodeFrom64(PartnerTypeId));
          
                await GetProperty_ById(USER_ID, PTypeId);
                await Task.WhenAll(LoadSavedAmenities(), LoadSavedShareType());
           
            IsLoading = false;

        }

        public void GoToRestorant()
        {

            var GroupId = EncodeAndDecode.EncodeTo64(Convert.ToString(GrpId));
            var PartnerTYPID = EncodeAndDecode.EncodeTo64(Convert.ToString(PTypeId));
            NavigationManager.NavigateTo($"/Basic_Information/{GroupId}/{PartnerTYPID}");
        }

        public void GoToPrtnerDoc()
        {
            var GroupId = EncodeAndDecode.EncodeTo64(Convert.ToString(GrpId));
            var PartnerTYPID = EncodeAndDecode.EncodeTo64(Convert.ToString(PTypeId));
            NavigationManager.NavigateTo($"/Partner_Documents/{GroupId}/{PartnerTYPID}");
        }

        #region edit
        public async Task GetProperty_ById(int USER_ID, int PROPERTY_TYPE_ID)
        {
            var restaurantTask = PropertyMasterServices.GetProperty_ById(USER_ID, PROPERTY_TYPE_ID);

            var bankTask = BankDetaiServices.BANK_DETAILS_BYID_USER(USER_ID);

            await Task.WhenAll(restaurantTask, bankTask);

            var result = await restaurantTask;
            var result1 = await bankTask;

            if (result != null)
            {
                propertyMasterView = result;
                //restaurantUserView.RESTAURANT_ID = result.RESTAURANT_ID;
            }

            if (result1 != null)
            {
                bankdetailvm = result1;
                //bankdetailvm.BANK_ID = result1.BANK_ID;
                //bankdetailvm.USER_ID = result1.USER_ID;
            }

            StateHasChanged();
        }




        private async Task LoadSavedAmenities()
        {
            var result =
                await AmenityMappingServices
                .GetListOf_AMENITYMAPPING(propertyMasterView.PROPERTY_ID);

            if (result != null)
            {
                AmenityListSaved = result.Select(x => new objAmenity_MappingViewModels
                {
                    AMENITY_MAPPING_ID = x.AMENITY_MAPPING_ID,
                    PROPERTY_ID = propertyMasterView.PROPERTY_ID,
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
                .GetLIST_ROOM_SHARING_TYPE(propertyMasterView.PROPERTY_ID);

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

        #endregion

        public void Back()
        {
            var GrpoupId = EncodeAndDecode.EncodeTo64(Convert.ToString(GrpId));
            NavigationManager.NavigateTo($"/Business_type_selector/{GrpoupId}");
        }

        #region submit
        public async Task Submit()
        {
          
                propertyMasterView.USER_ID = USER_ID;
                propertyMasterView.IS_SUBMIT = 1;
                //var result = await PropertyMasterServices.ADDUPDATE_PROPERTYMASTER(propertyMasterView, null, null);
                await PropertyMasterServices.ADDUPDATE_PROPERTYMASTER(propertyMasterView, AmenityListSaved, ShareTypeListSaved);
       
            bankdetailvm.IS_SUBMIT = 1;

            
            var result1 = await BankDetaiServices.ADDUPDATE_BANKDETAILS(bankdetailvm);
            StateHasChanged();
        }
        public async Task AdminSubmit()
        {
             propertyMasterView.IS_VERIFIED = 1;
            
            await PropertyMasterServices.ADDUPDATE_PROPERTYMASTER(propertyMasterView, AmenityListSaved, ShareTypeListSaved);
       
           
            StateHasChanged();
        }
        public async Task GoToDashboard()
        {
            if ( propertyMasterView.IS_VERIFIED == 1)
            {
                var PropertyId = EncodeAndDecode.EncodeTo64(Convert.ToString(propertyMasterView.PROPERTY_ID));
                NavigationManager.NavigateTo($"/Dashboard/{PropertyId}");
            }
        }

        #endregion


      

    }
}
