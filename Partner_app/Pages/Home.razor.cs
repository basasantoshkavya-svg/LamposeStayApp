using Blazored.LocalStorage;

using Blazored.LocalStorage;
using Microsoft.AspNetCore.Components;
using Partner_app.Services;
using Partner_app.Services.StayIn;
using Partner_app.Utilities;
using Partner_app.ViewModels.Food;
using Partner_app.ViewModels.Stay;

namespace Partner_app.Pages
{
    public partial class Home
    {
        PropertyMasterViewModels PropertyMasterViewM = new PropertyMasterViewModels();
        [Inject] public IPropertyMasterServices PropertyMasterServices { get; set; }
        [Inject] public NavigationManager NavigationManager { get; set; }
        [Inject] ILocalStorageService localStorage { get; set; }
        public int USER_ID { get; set; }
        public int PropertyId { get; set; }
        protected override async Task OnInitializedAsync()
        {

            #region Token
            await Task.Delay(2500);
            //USER_ID = await localStorage.GetItemAsync<int>("userId");
            //PropertyId = await localStorage.GetItemAsync<int>("propertyId");

            var token = await localStorage.GetItemAsync<string>("Lampose.Stay.partner_token");
            

            if (string.IsNullOrEmpty(token))
            {
                NavigationManager.NavigateTo("/GetStarted");
                return;
            }
            USER_ID = JwtHelper.GetUserId(token);
            PropertyId = JwtHelper.GetPropertyId(token);
            if (USER_ID == 0)
            {
                NavigationManager.NavigateTo("/GetStarted");
                return;
            }
            if (PropertyId == 0)
            {
                NavigationManager.NavigateTo("/OnBoard");
                return;
            }
            #endregion

            await GetProperty_MasterById(PropertyId);

            if (PropertyMasterViewM.PROPERTY_ID != 0 )
            {
                if (PropertyMasterViewM.PROPERTY_ID != 0 && PropertyMasterViewM.IS_VERIFIED != 1)
                {
                    var ParaGrpId = EncodeAndDecode.EncodeTo64(Convert.ToString(PropertyMasterViewM.GROUP_ID));
                    var PTypeId = EncodeAndDecode.EncodeTo64(Convert.ToString(PropertyMasterViewM.PROPERTY_TYPE_ID));
                    NavigationManager.NavigateTo($"/DocumentTracking/{ParaGrpId}/{PTypeId}");
                }
                else if (PropertyMasterViewM.PROPERTY_ID != 0 && PropertyMasterViewM.IS_VERIFIED == 1)
                {
                    var PropertyId = EncodeAndDecode.EncodeTo64(Convert.ToString(PropertyMasterViewM.PROPERTY_ID));
                    NavigationManager.NavigateTo($"/Dashboard/{PropertyId}");
                }

            }
            else
            {
                NavigationManager.NavigateTo("/OnBoard");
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


    }
}
