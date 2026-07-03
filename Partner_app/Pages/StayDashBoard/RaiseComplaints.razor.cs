using Blazored.LocalStorage;
using Blazored.Toast.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.JSInterop;
using Partner_app.Services.Common;
using Partner_app.Services.StayIn;
using Partner_app.Utilities;
using Partner_app.ViewModels.Common;
using Partner_app.ViewModels.Stay;
using System;
using System.ComponentModel;

namespace Partner_app.Pages.StayDashBoard
{
    public partial class RaiseComplaints
    {
        public List<ComplainViewModels> ComplainLst = new List<ComplainViewModels>();
        RaiseComplaintViewModels raisecomplain = new RaiseComplaintViewModels();
        PropertyMasterViewModels PropertyMasterVM = new PropertyMasterViewModels();
        [Inject] IComplainServices ComplainServices { get; set; }
        [Inject] ILocalStorageService localStorage { get; set; }
        [Inject] IFirebaseStorageService FirebaseStorageService { get; set; }
        [Inject] public NavigationManager NavigationManager { get; set; }
        [Inject] IImageServices ImageServices { get; set; }
        [Inject] public IToastService ToastService { get; set; }
        [Inject] IJSRuntime JS { get; set; }
        [Parameter] public string PropertyId { get; set; }

        public int SelectedCategoryId { get; set; }
        public int USER_ID;
        public int PROPERTY_ID { get; set; }
        const int MaxImages = 9;
        protected override async Task OnInitializedAsync()
        {
            var token = await localStorage.GetItemAsync<string>("Lampose.Stay.partner_token");
            USER_ID = JwtHelper.GetUserId(token);
            PROPERTY_ID = Convert.ToInt32(EncodeAndDecode.DecodeFrom64(PropertyId));
            await ComplainsList();

        }



        #region save

        public async Task HandleSumbit()
        {

            try
            {
                if (selectedFile != null)
                {
                    raisecomplain.IMAGE_URL =
                        await FirebaseStorageService.UploadImageAsync(selectedFile);
                }

                if (SelectedCategoryId == 0)
                {
                    Console.WriteLine("Please select category");
                    return;
                }

                var selectedCategory = ComplainLst.FirstOrDefault(x => x.CATEGORY_ID == SelectedCategoryId);


                var Complain = new RaiseComplaintViewModels()
                {

                    COMPLAINT_ID = raisecomplain.COMPLAINT_ID,
                    user_ID = USER_ID,
                    PROPERTY_ID = PROPERTY_ID,
                    CATEGORY_ID = SelectedCategoryId,
                    ISSUE_TITLE = raisecomplain.ISSUE_TITLE,
                    ISSUE_DESCRIPTION = raisecomplain.ISSUE_DESCRIPTION,
                    IMAGE_URL = raisecomplain.IMAGE_URL,
                    COMPLAINT_CODE = raisecomplain.COMPLAINT_CODE,
                    COMPLAINT_CATEGORY = raisecomplain.COMPLAINT_CATEGORY,
                    PRIORITY = raisecomplain.PRIORITY,
                    ASSIGNED_TO = raisecomplain.ASSIGNED_TO,
                    RESOLUTION_NOTES = raisecomplain.RESOLUTION_NOTES,
                    RESOLVED_DATE = raisecomplain.RESOLVED_DATE,
                    complaint_status = raisecomplain.complaint_status


                };

                var result = await ComplainServices.AddUpdate_Complaint(Complain);
                if (result)
                {

                    // Reset form
                    SelectedCategoryId = 0;
                    var PropertyId = EncodeAndDecode.EncodeTo64(Convert.ToString(PROPERTY_ID));
                    NavigationManager.NavigateTo($"/MyComplaints/{PropertyId}");
                }
                else
                {
                    Console.WriteLine("Save failed ❌");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            StateHasChanged();
        }


        #endregion save

        public async Task ComplainsList()
        {
            var result = await ComplainServices.GetListOf_ComplaintCategory();
            if (result != null)
            {
                foreach (var item in result)
                {

                    ComplainLst.Add(new ComplainViewModels()
                    {
                        CATEGORY_ID = item.CATEGORY_ID,
                        CATEGORY_NAME = item.CATEGORY_NAME,
                        DESCRIPTION = item.DESCRIPTION

                    });
                }

            }
            StateHasChanged();
        }

        public async Task back()
        {
            var PropertyId = EncodeAndDecode.EncodeTo64(Convert.ToString(PROPERTY_ID));
            NavigationManager.NavigateTo($"/MyComplaints/{PropertyId}");
        }

        #region image

        IBrowserFile selectedFile;
        string PreviewImage = null;

        async Task OnImageSelected(InputFileChangeEventArgs e)
        {
            selectedFile = e.File;

            // Validation
            if (!selectedFile.ContentType.StartsWith("image/"))
            {
                ToastService.ShowError("Only image allowed");
                return;
            }

            if (selectedFile.Size > 5 * 1024 * 1024)
            {
                ToastService.ShowError("Max 5MB allowed");
                return;
            }

            using var stream = selectedFile.OpenReadStream(5 * 1024 * 1024);
            using var ms = new MemoryStream();
            await stream.CopyToAsync(ms);

            PreviewImage =
                $"data:{selectedFile.ContentType};base64,{Convert.ToBase64String(ms.ToArray())}";
        }

        #endregion


        //int currentStep = 1;

        //string selectedCategory;
        //string hostelName;
        //string contactNumber;
        //string issueDescription;

        //void SelectCategory(string category)
        //{
        //    selectedCategory = category;
        //}

        //void NextStep()
        //{
        //    currentStep++;
        //}

        //void PrevStep()
        //{
        //    currentStep--;
        //}


    }
}
