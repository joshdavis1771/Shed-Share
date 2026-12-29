using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ShedShare.Core.Repositories;
using ShedShare.Infrastructure.Data;
using ShedShare.Infrastructure.Data.Repositories;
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
    services.AddScoped<IUnitOfWork, EfUnitOfWork>();

    return services;
  }
}
