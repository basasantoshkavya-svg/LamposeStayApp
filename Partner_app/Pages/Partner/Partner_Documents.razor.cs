using Blazored.LocalStorage;
using Blazored.Toast.Services;
using Microsoft.AspNetCore.Components;
using Partner_app.Services;
using Partner_app.Services.StayIn;
using Partner_app.Utilities;
using Partner_app.ViewModels.Food;
using Partner_app.ViewModels.Stay;
using System;
using System.Reflection;

namespace Partner_app.Pages.Partner
{
    public partial class Partner_Documents
    {
        PropertyMasterViewModels PropertyMasterVM = new PropertyMasterViewModels();
        validationsPropertyvm validationsProperty = new validationsPropertyvm();
        BankDetailsViewModels bankdetailvm = new BankDetailsViewModels();
        List<objAmenity_MappingViewModels> AmenityListSaved = new List<objAmenity_MappingViewModels>();
        List<objRoomType> ShareTypeListSaved = new List<objRoomType>();
        [Inject] IPropertyMasterServices PropertyMasterServices { get; set; }
        [Inject] IBankDetaiServices BankDetaiServices { get; set; }
        [Inject] public NavigationManager NavigationManager { get; set; }
        [Inject] public IToastService ToastService { get; set; }
        [Parameter] public string GroupId { get; set; }
        [Parameter] public string PartnerTYPID { get; set; }
        [Parameter] public string MOdTypeId { get; set; }
        [Inject] ILocalStorageService localStorage { get; set; }
        [Inject] IAmenityMappingServices AmenityMappingServices { get; set; }
        [Inject] IShareTypeServices ShareTypeServices { get; set; }
        public int GrpId { get; set; }
        public int PTypeId { get; set; }
        public int RestId { get; set; }

        public int USER_ID ;
        protected override async Task OnInitializedAsync()
        {
            var token = await localStorage.GetItemAsync<string>("Lampose.Stay.partner_token");
            USER_ID = JwtHelper.GetUserId(token);

            GrpId = Convert.ToInt32(EncodeAndDecode.DecodeFrom64(GroupId));
            PTypeId = Convert.ToInt32(EncodeAndDecode.DecodeFrom64(PartnerTYPID));
          
            bankdetailvm.USER_ID = USER_ID;
            
                await GetPropertyById(USER_ID, PTypeId);
                await Task.WhenAll( LoadSavedAmenities(), LoadSavedShareType());
           
           
        }
        #region SaveRestaurant
        public async Task SaveRes()
        {
         
                PropertyMasterVM.USER_ID = USER_ID;
                await PropertyMasterServices.ADDUPDATE_PROPERTYMASTER(PropertyMasterVM, AmenityListSaved,ShareTypeListSaved);
 
         
            

            var result1 = await BankDetaiServices.ADDUPDATE_BANKDETAILS(bankdetailvm);


            await Back();
           

            StateHasChanged();
        }
        #endregion




        public async Task GetPropertyById(int USER_ID, int PROPERTY_TYPE_ID)
        {

            var result = await PropertyMasterServices.GetProperty_ById(USER_ID, PROPERTY_TYPE_ID);
            if (result != null)
            {
                PropertyMasterVM = result;

            }

            var result1 = await BankDetaiServices.BANK_DETAILS_BYID_USER(USER_ID);
            if (result1 != null)
            {
                bankdetailvm = result1;
                bankdetailvm.BANK_ID = result1.BANK_ID;
                bankdetailvm.USER_ID = result1.USER_ID;
                bankdetailvm.BANK_NAME = result1.BANK_NAME;
                bankdetailvm.ACCOUNT_NUMBER = result1.ACCOUNT_NUMBER;
                bankdetailvm.IFSC_CODE = result1.IFSC_CODE;
                bankdetailvm.ACCOUNT_HOLDER_NAME = result1.ACCOUNT_HOLDER_NAME;
                bankdetailvm.BRANCH_NAME = result1.BRANCH_NAME;
                bankdetailvm.UPI_ID = result1.UPI_ID;
                bankdetailvm.BANK_VERIFIED = result1.BANK_VERIFIED;
                bankdetailvm.IS_SUBMIT = result1.IS_SUBMIT;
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
       

        public async Task Back()
        {
            var GrpuId = EncodeAndDecode.EncodeTo64(Convert.ToString(GrpId));
            var RestoTypeId = EncodeAndDecode.EncodeTo64(Convert.ToString(PTypeId));
            NavigationManager.NavigateTo($"/DocumentTracking/{GrpuId}/{RestoTypeId}");
        }
    }
}
