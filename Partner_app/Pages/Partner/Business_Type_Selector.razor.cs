using Blazored.LocalStorage;
using Microsoft.AspNetCore.Components;
using Partner_app.Services;
using Partner_app.Services.StayIn;
using Partner_app.Utilities;
using Partner_app.ViewModels.Food;
using Partner_app.ViewModels.Stay;

namespace Partner_app.Pages.Partner
{
    public partial class Business_Type_Selector 
    {
        public List<PropertyTypeMasterViewModels> PropertyTypeList = new List<PropertyTypeMasterViewModels>();

        [Inject] IPropertyTypeMasterServices PropertyTypeMasterServices { get; set; }
        [Inject] public NavigationManager NavigationManager { get; set; }
        [Inject] ILocalStorageService localStorage { get; set; }
        PropertyMasterViewModels PropertyMasterViewM = new PropertyMasterViewModels();
        [Inject] public IPropertyMasterServices PropertyMasterServices { get; set; }
        [Parameter] public string GrpId { get; set; }
        public int GID { get; set; }
        public int USER_ID { get; set; }
        public int PropertyId { get; set; }
        public int PROPTypeId { get; set; }
        public bool IsLoading = true;
        bool IsLocked = false;
        protected override async Task OnInitializedAsync()
        {
            GID = Convert.ToInt32(EncodeAndDecode.DecodeFrom64(GrpId));
            var token = await localStorage.GetItemAsync<string>("Lampose.Stay.partner_token");
            USER_ID = JwtHelper.GetUserId(token);
            PropertyId = JwtHelper.GetPropertyId(token);
            PROPTypeId = await localStorage.GetItemAsync<int>("PropertyTypeId");

            await PropertyTypeListMethod();
            await GetProperty_MasterById(PropertyId);


            IsLoading = false;
        }
      
        public async Task PropertyTypeListMethod()
        {
            var result = await PropertyTypeMasterServices.GetPropertyTypeList();
            if (result != null)
            {
                foreach (var item in result)
                {

                    PropertyTypeList.Add(new PropertyTypeMasterViewModels()
                    {
                        PROPERTY_TYPE_NAME = item.PROPERTY_TYPE_NAME,
                        PROPERTY_TYPE_ICON = item.PROPERTY_TYPE_ICON,
                        PROPERTY_TYPE_ID = item.PROPERTY_TYPE_ID

                    });
                }

            }
            StateHasChanged();
        }



        int? SelectedTypeId = null;
        void SelectType(int typeId)
        {
            SelectedTypeId = typeId;
        }



        public async Task GoToBasicInfo()
        {
            if (SelectedTypeId == null)
                return;
            //await localStorage.SetItemAsync("PropertyTypeId", SelectedTypeId);
            var ParaGrpId = EncodeAndDecode.EncodeTo64(Convert.ToString(GID));
            var PartnerTypeId = EncodeAndDecode.EncodeTo64(Convert.ToString(SelectedTypeId));
            NavigationManager.NavigateTo($"/DocumentTracking/{ParaGrpId}/{PartnerTypeId}");
        }

    
        public async Task GetProperty_MasterById(int PropertyId)
        {
            var result = await PropertyMasterServices.GetProperty_MasterById(PropertyId);

            if (result != null)
            {
                PropertyMasterViewM = result;

                if (PropertyMasterViewM.PROPERTY_ID != 0)
                {
                    SelectedTypeId = PropertyMasterViewM.PROPERTY_TYPE_ID;
                    IsLocked = true;
                }
                else
                {
                    var localTypeId = await localStorage.GetItemAsync<int>("PropertyTypeId");
                    if (localTypeId != 0)
                    {
                        SelectedTypeId = localTypeId;
                        IsLocked = false;
                    }
                    else
                    {
                        SelectedTypeId = null;
                        IsLocked = false;
                    }
                }
            }
            else
            {
                if (PropertyMasterViewM.PROPERTY_ID == 0)
                {
                    var localTypeId = await localStorage.GetItemAsync<int>("PropertyTypeId");

                    if (localTypeId != 0)
                    {
                        SelectedTypeId = localTypeId;
                        IsLocked = true;
                    }
                    else
                    {
                        SelectedTypeId = null;
                        IsLocked = false;
                    }
                }
                else
                {
                    IsLocked = false;
                }
            }

            StateHasChanged();
        }


    }

}
