using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ShedShare.Core.Notifications;
using ShedShare.Core.Repositories;
using ShedShare.Infrastructure.Data;
using ShedShare.Infrastructure.Data.Repositories;
using ShedShare.Infrastructure.Identity;
using ShedShare.Infrastructure.Notifications;
namespace ShedShare.Infrastructure;

public static class DependencyInjection
{
  public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
  {
    services.AddDbContext<ShedShareDbContext>(options =>
      options.UseSqlServer(connectionString));

    services.AddScoped<IGroupRepository, EfGroupRepository>();
    services.AddScoped<IItemRepository, EfItemRepository>();
    services.AddScoped<IBookingRepository, EfBookingRepository>();
    services.AddScoped<IMembershipRepository, EfMembershipRepository>();
    services.AddScoped<IHandoverRepository, EfHandoverRepository>();
    services.AddScoped<IWaitlistRepository, EfWaitlistRepository>();
    services.AddSingleton<INotifier, LoggingNotifier>();
    services.AddScoped<IUnitOfWork, EfUnitOfWork>();
    services.AddScoped<IUserDirectory, EfUserDirectory>();

    return services;
  }
}
