using Azure.Storage.Blobs;  // Provides Blob storage client classes
using Azure.Storage.Blobs.Models;  // Provides models like PublicAccessType

namespace Assignment1_EventSignup.Services
{
    public class BlobService  // Service class to handle Azure Blob Storage operations
    {
        private readonly IConfiguration _configuration;  // Used to read values from appsettings.json

        public BlobService(IConfiguration configuration)  // Constructor with dependency injection
        {
            _configuration = configuration;  // Assign configuration object
        }

        public async Task<string?> UploadFileAsync(IFormFile? file)  // Method to upload file and return URL
        {
            // Check if file is null or empty
            if (file == null || file.Length == 0)
                return null;

            // Get connection string and container name from configuration
            string connectionString = _configuration["AzureBlobStorage:ConnectionString"]!;
            string containerName = _configuration["AzureBlobStorage:ContainerName"]!;

            // Create Blob container client
            var containerClient = new BlobContainerClient(connectionString, containerName);

            // Create container if it doesn't exist and allow public access
            await containerClient.CreateIfNotExistsAsync(PublicAccessType.Blob);

            // Generate unique file name using GUID + original file extension
            string fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";

            // Get reference to blob (file) inside container
            var blobClient = containerClient.GetBlobClient(fileName);

            // Open file stream and upload to Azure Blob Storage
            using var stream = file.OpenReadStream();
            await blobClient.UploadAsync(stream, overwrite: true);

            // Return URL of uploaded file
            return blobClient.Uri.ToString();
        }
    }
}