using Partner_app.ViewModels.Stay;

namespace Partner_app.Services.StayIn
{
    public interface IPropertyGroupServices
    {
        Task<int> ADDUPDATE_PropertyGROUP(PropertyGroupViewModels PropertyGroupVm);
        Task<PropertyGroupViewModels> PropertyGROUP_MASTERById(int USER_ID);
    }
}
