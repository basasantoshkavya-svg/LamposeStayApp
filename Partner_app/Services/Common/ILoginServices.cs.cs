using Partner_app.ViewModels.Common;

namespace Partner_app.Services.Common
{
    public interface ILoginServices
    {
        Task<string> SendOTPAsync(string PhoneNumber);
        //Task<string> VerifyOTPLoginAsync(string PhoneNumber, string OTP);
        Task<LoginResponseViewModel> VerifyOTPAsync(LoginViewModels model);

        //Task<bool> VerifyOTPAsync(LoginViewModels model);

        #region MFMaster ModuleType UserType

        Task<IList<MFViewModels>> MF_Module_MASTERList();
        Task<IList<MFViewModels>> PartnerType_MASTERList();
        Task<IList<MFViewModels>> MF_orderstatus_MASTERList(int RESTAURANT_ID);
        Task<IList<MFViewModels>> MF_BOOK_STATUS_MASTERList(int PROPERTY_ID);

        #endregion




        #region UserMaster

        Task<bool> AddUpdateUser_MASTER(UserMasterViewModels UserMaster);
        Task<UserMasterViewModels> GetUser_ById(int USER_ID);

        Task<IList<UserMasterViewModels>> GETUSER_TYPE_DD();
        Task<IList<UserMasterViewModels>> GetUser_List(int USER_ID);




        #endregion

    }
}
