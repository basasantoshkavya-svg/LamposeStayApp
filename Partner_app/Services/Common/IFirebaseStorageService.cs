using Microsoft.AspNetCore.Components.Forms;

namespace Partner_app.Services.Common
{
    public interface IFirebaseStorageService
    {
        Task<string> UploadImageAsync(IBrowserFile file);
    }
}
