using Azure.Identity;
using Azure.Storage.Blobs;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ShedShare.Core.Notifications;
using ShedShare.Core.Photos;
using ShedShare.Core.Repositories;
using ShedShare.Infrastructure.Data;
using ShedShare.Infrastructure.Data.Repositories;
using ShedShare.Infrastructure.Identity;
using ShedShare.Infrastructure.Notifications;
using ShedShare.Infrastructure.Storage;

namespace ShedShare.Infrastructure;

public static class DependencyInjection
{
  public static IServiceCollection AddInfrastructure(
    this IServiceCollection services, string connectionString, string blobConnection)
  {
    services.AddDbContext<ShedShareDbContext>(options =>
      options.UseSqlServer(connectionString, sql => sql.EnableRetryOnFailure()));

    services.AddScoped<IGroupRepository, EfGroupRepository>();
    services.AddScoped<IMembershipRepository, EfMembershipRepository>();
    services.AddScoped<IItemRepository, EfItemRepository>();
    services.AddScoped<IBookingRepository, EfBookingRepository>();
    services.AddScoped<IHandoverRepository, EfHandoverRepository>();
    services.AddScoped<IWaitlistRepository, EfWaitlistRepository>();
    services.AddScoped<IUserDirectory, EfUserDirectory>();
    services.AddScoped<IUnitOfWork, EfUnitOfWork>();

    services.AddSingleton<INotifier, LoggingNotifier>();

    services.AddSingleton(CreateBlobServiceClient(blobConnection));
    services.AddSingleton<IPhotoStorage, BlobPhotoStorage>();

    return services;
  }

  // In Azure the setting is the account's blob URL, and the app signs in with its managed identity.
  // Locally it's a connection string such as UseDevelopmentStorage=true (Azurite).
  private static BlobServiceClient CreateBlobServiceClient(string setting) =>
    Uri.TryCreate(setting, UriKind.Absolute, out var uri) && uri.Scheme == Uri.UriSchemeHttps
      ? new BlobServiceClient(uri, new DefaultAzureCredential())
      : new BlobServiceClient(setting);
}
