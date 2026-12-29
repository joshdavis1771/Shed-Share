using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Azure.Storage.Sas;
using ShedShare.Core.Photos;

namespace ShedShare.Infrastructure.Storage;

public class BlobPhotoStorage(BlobServiceClient service, TimeProvider clock) : IPhotoStorage
{
  public const string ContainerName = "photos";
  private static readonly TimeSpan UploadLinkLife = TimeSpan.FromMinutes(10);
  private static readonly TimeSpan ReadLinkLife = TimeSpan.FromHours(1);

  private BlobContainerClient Container => service.GetBlobContainerClient(ContainerName);

  public async Task<UploadLink> CreateUploadLinkAsync(string blobPath)
  {
    var expiresAt = clock.GetUtcNow() + UploadLinkLife;
    var blob = Container.GetBlobClient(blobPath);
    var sas = NewSas(blobPath, BlobSasPermissions.Create | BlobSasPermissions.Write, expiresAt);

    var url = blob.CanGenerateSasUri
      ? blob.GenerateSasUri(sas)
      : Sign(blob, sas, await GetDelegationKeyAsync(expiresAt));

    return new UploadLink(blobPath, url, expiresAt);
  }

  public async Task<IReadOnlyDictionary<string, Uri>> CreateReadLinksAsync(IEnumerable<string> blobPaths)
  {
    var expiresAt = clock.GetUtcNow() + ReadLinkLife;
    var links = new Dictionary<string, Uri>();
    UserDelegationKey? key = null;

    foreach (var path in blobPaths.Distinct())
    {
      var blob = Container.GetBlobClient(path);
      var sas = NewSas(path, BlobSasPermissions.Read, expiresAt);

      if (blob.CanGenerateSasUri)
      {
        links[path] = blob.GenerateSasUri(sas); // Azurite, or an account key
      }
      else
      {
        key ??= await GetDelegationKeyAsync(expiresAt); // Azure with managed identity: one key per list
        links[path] = Sign(blob, sas, key);
      }
    }

    return links;
  }

  private static BlobSasBuilder NewSas(string path, BlobSasPermissions permissions, DateTimeOffset expiresAt) =>
    new(permissions, expiresAt)
    {
      BlobContainerName = ContainerName,
      BlobName = path,
      Resource = "b",
    };

  // With a managed identity there is no account key, so links are signed
  // with a user delegation key that Azure hands out to the identity
  private async Task<UserDelegationKey> GetDelegationKeyAsync(DateTimeOffset expiresAt) =>
    (await service.GetUserDelegationKeyAsync(
      new BlobGetUserDelegationKeyOptions(expiresAt) { StartsOn = clock.GetUtcNow().AddMinutes(-5) })).Value;

  private Uri Sign(BlobClient blob, BlobSasBuilder sas, UserDelegationKey key) =>
    new BlobUriBuilder(blob.Uri) { Sas = sas.ToSasQueryParameters(key, service.AccountName) }.ToUri();
}
