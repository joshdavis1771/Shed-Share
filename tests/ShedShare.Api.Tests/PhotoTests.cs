using System.Net;
using ShedShare.Api.Contracts;

namespace ShedShare.Api.Tests;

[Collection(ApiCollection.Name)]
public class PhotoTests(ShedShareApiFactory factory)
{
  [Fact]
  public async Task The_owner_gets_a_short_lived_upload_link_for_the_item()
  {
    var aroha = await factory.SignUpAsync("aroha");
    var (_, item) = await factory.GroupWithItemAsync(aroha, []);

    var response = await aroha.Client.PostJsonAsync(
      $"/api/items/{item.Id}/photos/upload-link", new UploadLinkRequest("ladder.JPG"));

    Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    var link = await response.ReadAsync<UploadLinkResponse>();
    Assert.StartsWith($"items/{item.Id}/", link.BlobPath);
    Assert.EndsWith(".jpg", link.BlobPath);
    Assert.Contains("sig=", link.UploadUrl.Query);
  }

  [Fact]
  public async Task Someone_else_cannot_get_an_upload_link()
  {
    var aroha = await factory.SignUpAsync("aroha");
    var ben = await factory.SignUpAsync("ben");
    var (_, item) = await factory.GroupWithItemAsync(aroha, [ben]);

    var response = await ben.Client.PostJsonAsync(
      $"/api/items/{item.Id}/photos/upload-link", new UploadLinkRequest("ladder.jpg"));

    Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
  }

  [Fact]
  public async Task Only_image_files_are_allowed()
  {
    var aroha = await factory.SignUpAsync("aroha");
    var (_, item) = await factory.GroupWithItemAsync(aroha, []);

    var response = await aroha.Client.PostJsonAsync(
      $"/api/items/{item.Id}/photos/upload-link", new UploadLinkRequest("virus.exe"));

    Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
  }

  [Fact]
  public async Task A_photo_from_another_item_cannot_be_attached()
  {
    var aroha = await factory.SignUpAsync("aroha");
    var (_, item) = await factory.GroupWithItemAsync(aroha, []);

    var response = await aroha.Client.PostJsonAsync(
      $"/api/items/{item.Id}/photos", new AddPhotoRequest("items/999999/stolen.jpg"));

    Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
  }
}
