using Blazored.LocalStorage;
using Microsoft.AspNetCore.Components;
using Partner_app.Services;
using Partner_app.Services.StayIn;
using Partner_app.Utilities;
using Partner_app.ViewModels.Food;
using Partner_app.ViewModels.Stay;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data;

namespace Partner_app.Pages
{
    public partial class OnBoard
    {
        PropertyGroupViewModels PropertyGroupVM = new PropertyGroupViewModels();
        [Inject] IPropertyGroupServices PropertyGroupServices { get; set; }
        [Inject] NavigationManager NavigationManager { get; set; }
        [Inject] ILocalStorageService localStorage { get; set; }

        public bool IsLoading = true;
        public int USER_ID;
        //public int GROUP_ID ;
        protected override async Task OnInitializedAsync()
        {
            var token = await localStorage.GetItemAsync<string>("Lampose.Stay.partner_token");
            if (string.IsNullOrEmpty(token))
            {
                return; 
            }
            USER_ID = JwtHelper.GetUserId(token);
            //USER_ID = await localStorage.GetItemAsync<int>("userId");   

            await PropertyGROUP_MASTERById(USER_ID);
           
           
            IsLoading = false;
        }



        #region Property Group Save

        public async Task SavePrpertyGroup()
        {
            //if (string.IsNullOrWhiteSpace(PropertyGroupVM.GROUP_NAME))
            //    return;

            var pgroupForm = new PropertyGroupViewModels()
            {
                GROUP_ID = PropertyGroupVM.GROUP_ID,
                GROUP_NAME = PropertyGroupVM.GROUP_NAME ?? "",
                USER_ID = USER_ID,
            };

            int savedGroupId = await PropertyGroupServices.ADDUPDATE_PropertyGROUP(pgroupForm);


            int groupIdToPass = savedGroupId > 0 ? savedGroupId : PropertyGroupVM.GROUP_ID;

            var paraId = EncodeAndDecode.EncodeTo64(groupIdToPass.ToString());

            NavigationManager.NavigateTo($"/Business_type_selector/{paraId}");

        }

        #endregion


        #region edit Property Group
        //public async Task PropertyGROUP_MASTERById(int USER_ID)
        //{

        //    var result = await PropertyGroupServices.PropertyGROUP_MASTERById(USER_ID);
        //    if (result != null)
        //    {
        //        PropertyGroupVM = result;
        //    }



        //        StateHasChanged();
        //}

        public async Task PropertyGROUP_MASTERById(int USER_ID)
        {
            var result = await PropertyGroupServices.PropertyGROUP_MASTERById(USER_ID);

            if (result != null)
            {
                PropertyGroupVM = result;
            }
            else
            {
                PropertyGroupVM = new PropertyGroupViewModels(); 
            }

            StateHasChanged();
        }


        #endregion

        bool IsConfirmed = false;

        public async Task EnableDetails()
        {
            IsConfirmed = true;
        }

        public async Task Back()
        {
            if (IsConfirmed)
            {
                IsConfirmed = false;
                return;
            }

            //NavigationManager.NavigateTo("/Select_partnerType");
        }
    }
}

