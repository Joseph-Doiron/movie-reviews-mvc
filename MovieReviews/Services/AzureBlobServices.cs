
using Azure.Storage.Blobs;

namespace MovieReviews.Services
{
    public class AzureBlobServices : IAzureBlobService
    {
        private readonly IConfiguration _configuration;

        private readonly BlobServiceClient _blobServiceClient;
        private string containerName;
        public AzureBlobServices(IConfiguration configuration)
        {
            _configuration = configuration;

            containerName = _configuration["AZ_STORAGE_CONTAINER_NAME"];

            string connectionString = _configuration["AZ_STORAGE_CONNECTION_STRING"];

            _blobServiceClient = new BlobServiceClient(connectionString);
        }
        public async Task<string> UploadFileAsync(IFormFile file, string filename)
        {
            // 1. Create a container client for the container in Azure Storage (i.e., "uploads")
            var containerClient = _blobServiceClient.GetBlobContainerClient(containerName);

            // 2. Get the blob client
            var blobClient = containerClient.GetBlobClient(filename);

            // Upload the file
            using (var stream = file.OpenReadStream())
            {
                await blobClient.UploadAsync(stream, overwrite: true);
            }

            return blobClient.Uri.ToString(); // return the blob's URL with blobClient.Uri.ToString();
        }
    }
}
