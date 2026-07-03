using Partner_app.ViewModels.Stay;

namespace Partner_app.Services.StayIn
{
    public interface IPropertyTypeMasterServices
    {
        Task<IList<PropertyTypeMasterViewModels>> GetPropertyTypeList();
    }
}
