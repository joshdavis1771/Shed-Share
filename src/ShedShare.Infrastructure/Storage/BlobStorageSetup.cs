using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;

namespace ShedShare.Infrastructure.Storage;

public static class BlobStorageSetup
{
  // Azurite only: create the container and let the Vite dev server upload to it.
  // In Azure, Terraform does both.
  public static async Task PrepareForDevelopmentAsync(BlobServiceClient service, string webOrigin)
  {
    await service.GetBlobContainerClient(BlobPhotoStorage.ContainerName).CreateIfNotExistsAsync();

    var properties = (await service.GetPropertiesAsync()).Value;
    properties.Cors =
    [
      new BlobCorsRule
      {
        AllowedOrigins = webOrigin,
        AllowedMethods = "GET,PUT,HEAD,OPTIONS",
        AllowedHeaders = "*",
        ExposedHeaders = "*",
        MaxAgeInSeconds = 3600,
      },
    ];
    await service.SetPropertiesAsync(properties);
  }
}
