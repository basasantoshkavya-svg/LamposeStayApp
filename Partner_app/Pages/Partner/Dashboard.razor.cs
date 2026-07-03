using Blazored.LocalStorage;
using Microsoft.AspNetCore.Components;
using Partner_app.Services.Common;
using Partner_app.Services.StayIn;
using Partner_app.Utilities;
using Partner_app.ViewModels.Common;
using Partner_app.ViewModels.Stay;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;

namespace Partner_app.Pages.Partner
{
    public partial class Dashboard
    {
        [Parameter] public string  PropertyId { get; set;}
        [Inject] public NavigationManager NavigationManager { get; set; }
        [Inject] ILocalStorageService localStorage { get; set; }
        [Inject] IShareTypeServices ShareTypeServices { get; set; }
        public List<MFViewModels> BookingStatus = new List<MFViewModels>();

        PropertyMasterViewModels PropertyMasterViewM = new PropertyMasterViewModels();
        public List<ROOM_SHARING_TYPE> RoomList = new List<ROOM_SHARING_TYPE>();
        [Inject] ILoginServices LoginServices { get; set; }
        [Inject] public IPropertyMasterServices PropertyMasterServices { get; set; }
        public int PropId { get; set; }
        private bool isActive = false;

        PropertyMasterViewModels PropertyVM = new PropertyMasterViewModels();
        [Inject] public IPropertyMasterServices propertyMasterServices { get; set; }
        protected override async Task OnInitializedAsync()
        {
            PropId = Convert.ToInt32(EncodeAndDecode.DecodeFrom64(PropertyId));
            await GetProperty_MasterById(PropId);
            await ShareTypeList(PropId);
            await BookingStatusLst(PropId);
            StateHasChanged();
        }
        public async Task GetProperty_MasterById(int PropertyId)
        {
            var result = await PropertyMasterServices.GetProperty_MasterById(PropertyId);

            if (result != null)
            {
                PropertyMasterViewM = result;
               // Console.WriteLine($"DB ACTIVE VALUE : {PropertyMasterViewM.ACTIVE}");
                isActive = Convert.ToBoolean(PropertyMasterViewM.ACTIVE);
            }

            StateHasChanged();
        }
        public void NavigateToPage(string pageName)
        {
            var PropertId = EncodeAndDecode.EncodeTo64(Convert.ToString(PropId));
            var PropertTypeId = EncodeAndDecode.EncodeTo64(Convert.ToString(PropertyMasterViewM.PROPERTY_TYPE_ID));
                
            switch (pageName)
            {
                case "ManageBooking":
                    NavigationManager.NavigateTo($"/ManageBooking/{PropertId}");
                    break;

                case "MyComplaints":
                    NavigationManager.NavigateTo($"/MyComplaints/{PropertId}");
                    break;
                case "SubscriptionManagement":
                    NavigationManager.NavigateTo($"/SubscriptionManagement/{PropertId}");
                    break;
                case "Orders":
                    NavigationManager.NavigateTo($"/Orders/{PropertId}");
                    break;
                case "Manage_ShareTypes":
                    NavigationManager.NavigateTo($"/Manage_ShareTypes/{PropertId}/{PropertTypeId}");
                    break;
                case "ReferFriend":
                    NavigationManager.NavigateTo($"/ReferFriend/{PropertId}");
                    break;

                default:
                    Console.WriteLine("Invalid Page");
                    break;
            }
        }

        #region Toggle
        
        private async Task OnToggleChanged(ChangeEventArgs e)
        {
            isActive = (bool)e.Value;
            //Console.WriteLine($"PropertyId: {PropId}");
            //Console.WriteLine($"Active: {Convert.ToInt32(isActive)}");
            var result = await propertyMasterServices.ToggleOnOff_PropertyMaster(
                PropId,
                Convert.ToInt32(isActive)
            );
            //Console.WriteLine($"Result: {result}");

            // 🔥 IMPORTANT: Reload from DB
            await GetProperty_MasterById(PropId);
        }

        //private async Task OnToggleChanged(ChangeEventArgs e)
        //{
        //    isActive = (bool)e.Value;

        //    await propertyMasterServices.ToggleOnOff_PropertyMaster(
        //        PropId,
        //        Convert.ToInt32(isActive)
        //    );
        //}

       // alternative methods if again issue comes
        //private bool isProcessing = false;

        //private async Task OnToggleChanged(ChangeEventArgs e)
        //{
        //    if (isProcessing) return;

        //    try
        //    {
        //        isProcessing = true;

        //        isActive = (bool)e.Value;

        //        await propertyMasterServices.ToggleOnOff_PropertyMaster(
        //            PropId,
        //            Convert.ToInt32(isActive)
        //        );

        //        await GetProperty_MasterById(PropId);
        //    }
        //    finally
        //    {
        //        isProcessing = false;
        //    }
        //}
        #endregion



        public async Task ShareTypeList(int PROPERTY_ID)
        {
            RoomList = new List<ROOM_SHARING_TYPE>();

            var result = await ShareTypeServices.GetLIST_ROOM_SHARING_TYPE(PROPERTY_ID);

            if (result != null)
            {
                foreach (var item in result)
                {
                    RoomList.Add(new ROOM_SHARING_TYPE()
                    {
                        ROOM_SHARING_TYPE_ID = item.ROOM_SHARING_TYPE_ID,
                        PROPERTY_ID = item.PROPERTY_ID,
                        ROOM_TYPE_ID = item.ROOM_TYPE_ID,
                        SHARING_COST = item.SHARING_COST,
                        ACTIVE = item.ACTIVE
                    });
                }
            }

            StateHasChanged();
        }


        private async Task ShareToggle(ROOM_SHARING_TYPE item)
        {
            int ACTIVE = item.ACTIVE == 1 ? 0 : 1;

            bool result = await ShareTypeServices.UpdateShareToggle(
                item.ROOM_SHARING_TYPE_ID,
                ACTIVE
            );

            if (result)
            {
                item.ACTIVE = ACTIVE;
            }

            StateHasChanged();
        }


        
        public async Task BookingStatusLst(int PROPERTY_ID)
        {
            BookingStatus = new List<MFViewModels>();

            var result = await LoginServices.MF_BOOK_STATUS_MASTERList(PROPERTY_ID);

            if (result != null)
            {
                BookingStatus = result.ToList();
            }

            StateHasChanged();
        }
        public int TotalBookingCount
        {
            get
            {
                return BookingStatus?.Sum(x => x.BookingCount) ?? 0;
            }
        }
    }
}

