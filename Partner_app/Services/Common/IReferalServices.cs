using Partner_app.ViewModels.Common;

namespace Partner_app.Services.Common
{
    public interface IReferalServices
    {
        Task<bool> AddReferral(ReferalViewModels ReferralVm);
        Task<ReferalViewModels> Get_ReferralMaster_ByReferralCode(string ReferralCode);
        Task<ReferalViewModels> Get_ReferralMaster_ByUserId(int User_Id);
    }
}
