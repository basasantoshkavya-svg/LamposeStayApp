using Partner_app.ViewModels.Common;
using Partner_app.ViewModels.Stay;
using System.Data;

namespace Partner_app.Services.StayIn
{
    public interface IPropertyMasterServices
    {
        Task<bool> ADDUPDATE_PROPERTYMASTER(PropertyMasterViewModels PropertyMasterVM, List<objAmenity_MappingViewModels> objAmenity_MappingViewModels, List<objRoomType> objRoomType);
        Task<PropertyMasterViewModels> GetProperty_MasterById(int PROPERTY_ID);
        Task<bool> DeleteProperty_Master(int PROPERTY_ID, int USER_ID);
        Task<IList<PropertyMasterViewModels>> GetProperty_MasterList();

        Task<PropertyMasterViewModels> GetProperty_ById(int USER_ID, int PROPERTY_TYPE_ID);

        Task<IList<MFViewModels>> MF_HOSTELTYPE_MASTERList();
        Task<bool> ToggleOnOff_PropertyMaster(int PROPERTY_ID, int ACTIVE);
    }
}
