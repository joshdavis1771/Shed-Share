using Microsoft.AspNetCore.Authentication.BearerToken;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Time.Testing;
using ShedShare.Api.BackgroundJobs;
using ShedShare.Infrastructure.Data;

namespace ShedShare.Api.Tests;

public class ShedShareApiFactory : WebApplicationFactory<Program>
{
  // A fixed start so dates in tests never go stale. Tests move it forward.
  public FakeTimeProvider Clock { get; } = new(new DateTimeOffset(2027, 3, 1, 9, 0, 0, TimeSpan.Zero));

  private static string ConnectionString =>
    Environment.GetEnvironmentVariable("SHEDSHARE_TEST_DB")
    ?? "Server=localhost,1433;Database=ShedShare_Tests;User Id=sa;" +
       $"Password={Environment.GetEnvironmentVariable("SA_PASSWORD")};TrustServerCertificate=True";

  protected override void ConfigureWebHost(IWebHostBuilder builder)
  {
    builder.UseEnvironment("Testing"); // no dev seed data, no user secrets
    builder.UseSetting("ConnectionStrings:Default", ConnectionString);
    builder.UseSetting("ConnectionStrings:Blobs", "UseDevelopmentStorage=true"); // signing links needs no network

    builder.ConfigureTestServices(services =>
    {
      services.RemoveAll<TimeProvider>();
      services.AddSingleton<TimeProvider>(Clock);

      // Tests run the sweep themselves, after moving the clock
      var sweep = services.Single(d => d.ImplementationType == typeof(HourlySweep));
      services.Remove(sweep);

      // Tests move the clock forward by days, so keep test tokens valid for a month
      services.Configure<BearerTokenOptions>(IdentityConstants.BearerScheme,
        options => options.BearerTokenExpiration = TimeSpan.FromDays(30));
    });
  }

  protected override IHost CreateHost(IHostBuilder builder)
  {
    var host = base.CreateHost(builder);

    using var scope = host.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<ShedShareDbContext>();
    db.Database.EnsureDeleted();
    db.Database.Migrate();

    return host;
  }
}
