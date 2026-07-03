using Partner_app.ViewModels.Food;

namespace Partner_app.Services
{
    public interface IBankDetaiServices
    {
        Task<bool> ADDUPDATE_BANKDETAILS(BankDetailsViewModels BankDetails);
        Task<IList<BankDetailsViewModels>> GetListOf_UserBankDetails();
        Task<BankDetailsViewModels> GetBANK_DETAILS_ById(int BANK_ID);
        Task<BankDetailsViewModels> BANK_DETAILS_BYID_USER(int USER_ID);
    }
}
