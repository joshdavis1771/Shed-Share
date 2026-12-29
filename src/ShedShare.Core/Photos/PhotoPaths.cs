using ShedShare.Core.Exceptions;

namespace ShedShare.Core.Photos;

public static class PhotoPaths
{
  private static readonly string[] AllowedExtensions = [".jpg", ".jpeg", ".png", ".webp", ".heic"];

  public static string ForItem(int itemId, string fileName) => $"items/{itemId}/{NewName(fileName)}";

  public static string ForBooking(int bookingId, string fileName) => $"bookings/{bookingId}/{NewName(fileName)}";

  // Stops someone attaching a photo that was uploaded for a different item or booking
  public static bool BelongsToItem(string path, int itemId) =>
    path.StartsWith($"items/{itemId}/", StringComparison.Ordinal) && !path.Contains("..");

  public static bool BelongsToBooking(string path, int bookingId) =>
    path.StartsWith($"bookings/{bookingId}/", StringComparison.Ordinal) && !path.Contains("..");

  private static string NewName(string fileName)
  {
    var extension = Path.GetExtension(fileName).ToLowerInvariant();
    if (!AllowedExtensions.Contains(extension))
    {
      throw ShedShareException.BadRequest("Photos must be JPG, PNG, WebP or HEIC.");
    }
    return $"{Guid.NewGuid():N}{extension}";
  }
}
