using Partner_app.ViewModels.Common;
using System.Collections.Generic;
using System.Data;

namespace Partner_app.Services.Common
{
    public interface IImageServices
    {
        Task<bool> ADDUPDATE_IMAGES_MASTER(int USER_ID, List<objImageMasterViewModels> objImageMasterViewModels);
        Task<ImageMasterViewModels> GET_IMAGES_MASTER_BYID(int PROPERTY_ID);
        Task<IList<ImageMasterViewModels>> GETLIST_IMAGES_MASTER(int PROPERTY_ID);
        Task<bool> IMAGES_MASTER_DELETE(int IMAGE_ID, int UserId);
    }
}
