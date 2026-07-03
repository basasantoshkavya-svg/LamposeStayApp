using Blazored.LocalStorage;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using Partner_app.Services.Common;
using Partner_app.Utilities;
using Partner_app.ViewModels.Common;

namespace Partner_app.Pages.StayDashBoard
{
    public partial class ReferFriend
    {
        [Inject] public NavigationManager NavigationManager { get; set; }
        [Inject] public ILocalStorageService localStorage { get; set; }
        UserMasterViewModels userMasterViewModels = new UserMasterViewModels();
        [Inject] ILoginServices LoginServices { get; set; }

        [Inject] IJSRuntime JS { get; set; }
        [Parameter] public string PropertyId { get; set; }
        public int PROPERTY_ID { get; set; }
        public int USER_ID { get; set; }
        protected override async Task OnInitializedAsync()
        {
            var token = await localStorage.GetItemAsync<string>("Lampose.Stay.partner_token");
            USER_ID = JwtHelper.GetUserId(token);

            if (!string.IsNullOrEmpty(PropertyId))
            {
                PROPERTY_ID = Convert.ToInt32(
                    EncodeAndDecode.DecodeFrom64(PropertyId)
                );
            }
            //await GetUser_ById(USER_ID);
        }

        //public async Task GetUser_ById(int USER_ID)
        //{

        //    var result = await LoginServices.GetUser_ById(USER_ID);
        //    if (result != null)
        //    {
        //        userMasterViewModels = result;
        //    }

        //}

        public async Task Back()
        {
            var PropertyId = EncodeAndDecode.EncodeTo64(Convert.ToString(PROPERTY_ID));
            NavigationManager.NavigateTo($"/Dashboard/{PropertyId}");
        }
        //public void Task Back()
        //{
        //    var PropertyId = EncodeAndDecode.EncodeTo64(Convert.ToString(PROPERTY_ID));
        //    NavigationManager.NavigateTo($"/Dashboard/{PropertyId}");
        //}
    }
}
