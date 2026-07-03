using Partner_app.ViewModels.Stay;

namespace Partner_app.Services.StayIn
{
    public interface IComplainServices
    {
        Task<bool> AddUpdateComplaintCategory(ComplainViewModels complaintsvm);
        Task<ComplainViewModels> GetComplaintCategory_ById(int CATEGORY_ID);
        Task<IList<ComplainViewModels>> GetListOf_ComplaintCategory();





        #region Raise Complaint

        Task<bool> AddUpdate_Complaint(RaiseComplaintViewModels raiseVm);
        Task<RaiseComplaintViewModels> Get_Complaint_ById(int COMPLAINT_ID);
        Task<IList<RaiseComplaintViewModels>> GetListOf_Complaints();

        #endregion
    }
}
