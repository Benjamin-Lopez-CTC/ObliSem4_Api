using Microsoft.AspNetCore.Http;

namespace ObliSem4Api.Interfaces
{
    public interface ICloudinaryService
    {
        Task<(string PublicId, string Url)> UploadFileAsync(IFormFile file);

        Task DeleteFileAsync(string publicId);
    }
}
