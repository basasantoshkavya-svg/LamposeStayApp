using Blazored.LocalStorage;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using Partner_app.Utilities;
using Partner_app.ViewModels.Stay;

namespace Partner_app.Pages.Partner
{
    public partial class Notifications
    {
        [Inject] public NavigationManager NavigationManager { get; set; }
        [Inject] public ILocalStorageService localStorage { get; set; }
        [Inject] IJSRuntime JS { get; set; }
        [Parameter] public string PropertyId { get; set; }
        public int PROPERTY_ID { get; set; }
        protected override async Task OnInitializedAsync()
        {
            var token = await localStorage.GetItemAsync<string>("Lampose.Stay.partner_token");

            if (!string.IsNullOrEmpty(PropertyId))
            {
                PROPERTY_ID = Convert.ToInt32(
                    EncodeAndDecode.DecodeFrom64(PropertyId)
                );
            }
        }
        public void Back()
        {
            var PropertyId = EncodeAndDecode.EncodeTo64(Convert.ToString(PROPERTY_ID));
            NavigationManager.NavigateTo($"/Dashboard/{PropertyId}");
        }

    }
}
