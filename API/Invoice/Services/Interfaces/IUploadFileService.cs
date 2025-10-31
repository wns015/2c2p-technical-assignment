using Invoice.Models;

namespace Invoice.Services.Interfaces
{
    public interface IUploadFileService
    {
        Task<string> UploadFile(IFormFile file);

        Task<string> ResetData();
    }
}
