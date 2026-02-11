using System.Net;

namespace MovieReviews.Services
{
    public interface IAzureBlobService
    {
        public Task<string> UploadFileAsync(IFormFile file, string filename);
    }
}
