using Blazored.LocalStorage;
using Microsoft.AspNetCore.Components;
using Partner_app.Services.StayIn;
using Partner_app.Utilities;
using Partner_app.ViewModels.Stay;

namespace Partner_app.Pages.StayDashBoard
{
    public partial class MyComplaints
    {
        public List<RaiseComplaintViewModels> RaiseComp = new List<RaiseComplaintViewModels>();
        [Inject] IComplainServices ComplainServices { get; set; }
        [Inject] ILocalStorageService localStorage { get; set; }
        [Inject] public NavigationManager NavigationManager { get; set; }
        [Parameter] public string PropertyId { get; set; }

        public int PROPERTY_ID { get; set; }
        public int USER_ID;
        protected override async Task OnInitializedAsync()
        {
            var token = await localStorage.GetItemAsync<string>("Lampose.Stay.partner_token");
            USER_ID = JwtHelper.GetUserId(token);
            PROPERTY_ID = Convert.ToInt32(EncodeAndDecode.DecodeFrom64(PropertyId));
            await RaiseCompLst();

        }
        public async Task RaiseCompLst ()
        {
            var result = await ComplainServices.GetListOf_Complaints();
            if (result != null)
            {
                foreach (var item in result)
                {

                    RaiseComp.Add(new RaiseComplaintViewModels()
                    {
                        COMPLAINT_ID = item.COMPLAINT_ID,
                        PROPERTY_ID = item.PROPERTY_ID,
                        CATEGORY_ID=item.CATEGORY_ID,
                        ISSUE_DESCRIPTION = item.ISSUE_DESCRIPTION,
                        RESOLVED_DATE=item.RESOLVED_DATE,
                        CATEGORY_NAME = item.CATEGORY_NAME,
                        CREATED_DATE = item.CREATED_DATE,
                        IMAGE_URL = item.IMAGE_URL,
                        complaint_status = item.complaint_status
                    });
                }

            }
            StateHasChanged();
        }
        public async Task back()
        {
            var PropertyId = EncodeAndDecode.EncodeTo64(Convert.ToString(PROPERTY_ID));
            NavigationManager.NavigateTo($"/Dashboard/{PropertyId}");
        }
        public async Task GoToRaiseComplaints()
        {
            var PropertyId = EncodeAndDecode.EncodeTo64(Convert.ToString(PROPERTY_ID));
            NavigationManager.NavigateTo($"/RaiseComplaints/{PropertyId}");
        }
    }
}
