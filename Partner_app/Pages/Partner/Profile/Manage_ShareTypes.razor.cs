using Blazored.LocalStorage;
using Microsoft.AspNetCore.Components;
using Partner_app.Services.StayIn;
using Partner_app.Utilities;
using Partner_app.ViewModels.Stay;

namespace Partner_app.Pages.Partner.Profile
{
    public partial class Manage_ShareTypes
    {
        PropertyMasterViewModels propertyMasterView = new PropertyMasterViewModels();
        public List<ShareTypeViewModels> ShareTypeList = new();
        public PropertyMasterViewModels PropertyMasterVM = new();
        List<objRoomType> ShareTypeListSaved = new List<objRoomType>();
        Amenity_MappingViewModels Amenity_MappingVM = new Amenity_MappingViewModels();
        public List<AmenityMasterViewModels> AmenityList = new List<AmenityMasterViewModels>();
        [Inject] IAmenityMappingServices AmenityMappingServices { get; set; }
        [Inject] public IPropertyMasterServices PropertyMasterServices { get; set; }
        [Inject] public IShareTypeServices ShareTypeServices { get; set; }
        [Inject] public NavigationManager NavigationManager { get; set; }
        [Inject] public ILocalStorageService localStorage { get; set; }
        [Parameter] public string PropertyId { get; set; }
        [Parameter] public string PropertTypeId { get; set; }
        public bool ShowAmenityError = false;
        public bool ShowRoomCostError = false;
        public bool ShowRoomTypeError = false;
        public int PROPERTY_ID { get; set; }
        public int PTypeId { get; set; }
        public int Id { get; set; }
        public int USER_ID;

        protected override async Task OnInitializedAsync()
        {
            var token = await localStorage.GetItemAsync<string>("Lampose.Stay.partner_token");
            USER_ID = JwtHelper.GetUserId(token);
            PROPERTY_ID = Convert.ToInt32(EncodeAndDecode.DecodeFrom64(PropertyId));
            PTypeId = Convert.ToInt32(EncodeAndDecode.DecodeFrom64(PropertTypeId));

            await GetProperty_ById(USER_ID, PTypeId);

            await LIST_AD_ST_ROOM_TYPE_MASTER();
            await GetAmenityList();

            await LoadSavedShareType();
            await LoadSavedAmenities();
        }
       

        private async Task LoadSavedShareType()
        {
            var savedList = await ShareTypeServices.GetLIST_ROOM_SHARING_TYPE(PROPERTY_ID);

            if (savedList == null || !savedList.Any())
                return;

            foreach (var item in ShareTypeList)
            {
                var saved = savedList.FirstOrDefault(x =>
                    x.ROOM_TYPE_ID == item.ROOM_TYPE_ID);

                if (saved != null)
                {
                    item.IsSelected = true;
                    item.Cost = saved.SHARING_COST;
                    item.ACTIVE = saved.ACTIVE;
                }
            }

            StateHasChanged();
        }


        public async Task LIST_AD_ST_ROOM_TYPE_MASTER()
        {
            var result = await ShareTypeServices.LIST_AD_ST_ROOM_TYPE_MASTER();
            if (result != null)
            {
                //foreach (var item in result)
                //{
                //    ShareTypeList.Add(new ShareTypeViewModels()
                //    {
                //        ROOM_TYPE_ID = item.ROOM_TYPE_ID,
                //        SHARING_TYPE = item.SHARING_TYPE,
                //        DESCRIPTION = item.DESCRIPTION,
                //        USER_ID = item.USER_ID,

                //    }); }
                ShareTypeList=result.ToList();

            }
        }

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
        private async Task LoadSavedAmenities()
        {

            var savedList = await AmenityMappingServices.GetListOf_AMENITYMAPPING(PROPERTY_ID);

            if (savedList == null)
                return;

            foreach (var amenity in AmenityList)
            {
                amenity.IsSelected = savedList.Any(x =>
                    x.AMENITY_ID == amenity.AMENITY_ID);
            }

            StateHasChanged();
        }

        public async Task GetProperty_ById(int USER_ID, int PROPERTY_TYPE_ID)
        {
            var result = await PropertyMasterServices.GetProperty_ById(USER_ID, PROPERTY_TYPE_ID);

            if (result != null)
            {
                PropertyMasterVM = result;
            }

            StateHasChanged();
        }

        public bool IsShareTypeEdit = false;
        public bool IsAmenityEdit = false;
        public bool IsPriceEdit = false;

        public async Task SaveManageShareTypes()
        {
            ShowAmenityError = false;
            ShowRoomTypeError = false;
            ShowRoomCostError = false;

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

            PropertyMasterVM.USER_ID = USER_ID;
            PropertyMasterVM.PROPERTY_ID = PROPERTY_ID;

            var amenities = AmenityList
                .Where(x => x.IsSelected)
                .Select(x => new objAmenity_MappingViewModels
                {
                    AMENITY_MAPPING_ID = PropertyMasterVM.AMENITY_MAPPING_ID,
                    PROPERTY_ID = PROPERTY_ID,
                    AMENITY_ID = x.AMENITY_ID,
                    IS_AVAILABLE = PropertyMasterVM.IS_AVAILABLE,
                    IS_PAID = PropertyMasterVM.IS_PAID,
                    AMENITY_COST = 0
                })
                .ToList();

            var shareTypes = ShareTypeList
                .Where(x => x.IsSelected)
                .Select(x => new objRoomType
                {
                    ROOM_SHARING_TYPE_ID = PropertyMasterVM.ROOM_SHARING_TYPE_ID,
                    PROPERTY_ID = PROPERTY_ID,
                    ROOM_TYPE_ID = x.ROOM_TYPE_ID,
                    SHARING_COST = x.Cost ?? 0,
                    ACTIVE = x.ACTIVE,
                })
                .ToList();

            var result = await PropertyMasterServices.ADDUPDATE_PROPERTYMASTER(
                PropertyMasterVM,
                amenities,
                shareTypes
            );

            IsShareTypeEdit = false;
            IsAmenityEdit = false;
            IsPriceEdit = false;

            await LoadSavedShareType();
            await LoadSavedAmenities();

            StateHasChanged();
        }

        public void OnshareTypeCheck(ShareTypeViewModels items)
        {
            items.IsSelected = ! items.IsSelected;
            items.ACTIVE = Convert.ToInt32(items.IsSelected);
        }

        public void Back()
        {
            var PropertyId = EncodeAndDecode.EncodeTo64(Convert.ToString(PROPERTY_ID));
            NavigationManager.NavigateTo($"/Dashboard/{PropertyId}");
        }
    }
}
