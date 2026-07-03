using Partner_app.ViewModels.Stay;

namespace Partner_app.Services.StayIn
{
    public interface IAmenityMappingServices
    {
        Task<Amenity_MappingViewModels> Get_AMENITYMAPPING_BYID(int ID);
        Task<IList<Amenity_MappingViewModels>> GetListOf_AMENITYMAPPING(int PROPERTY_ID);
        #region AmenityMater
        Task<IList<AmenityMasterViewModels>> GetListOf_AmenityMaster();
        #endregion
    }
}
