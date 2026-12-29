using ShedShare.Core.Photos;

namespace ShedShare.Api.Contracts;

public record UploadLinkRequest(string FileName);

public record UploadLinkResponse(string BlobPath, Uri UploadUrl, DateTimeOffset ExpiresAt)
{
  public static UploadLinkResponse From(UploadLink link) => new(link.BlobPath, link.UploadUrl, link.ExpiresAt);
}

public record AddPhotoRequest(string BlobPath);

public record PhotoResponse(int Id, Uri Url);
