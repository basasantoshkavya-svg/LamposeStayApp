using Partner_app.ViewModels.Stay;

namespace Partner_app.Services.StayIn
{
    public interface IShareTypeServices
    {
       
        Task<IList<ShareTypeViewModels>> LIST_AD_ST_ROOM_TYPE_MASTER();
        Task<IList<ROOM_SHARING_TYPE>> GetLIST_ROOM_SHARING_TYPE(int PROPERTY_ID);
        Task<bool> UpdateShareToggle(int ROOM_SHARING_TYPE_ID, int ACTIVE);

    }
}
