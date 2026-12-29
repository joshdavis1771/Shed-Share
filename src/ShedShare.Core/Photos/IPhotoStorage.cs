namespace ShedShare.Core.Photos;

public record UploadLink(string BlobPath, Uri UploadUrl, DateTimeOffset ExpiresAt);

// The browser uploads straight to storage with a short-lived link,
// so photo bytes never pass through the API
public interface IPhotoStorage
{
  Task<UploadLink> CreateUploadLinkAsync(string blobPath);
  Task<IReadOnlyDictionary<string, Uri>> CreateReadLinksAsync(IEnumerable<string> blobPaths);
}
