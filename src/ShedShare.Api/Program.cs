using System.Text.Json.Serialization;
using Azure.Monitor.OpenTelemetry.AspNetCore;
using Azure.Storage.Blobs;
using FluentValidation;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Identity;
using ShedShare.Api.Auth;
using ShedShare.Api.BackgroundJobs;
using ShedShare.Api.Errors;
using ShedShare.Api.Validation;
using ShedShare.Api.Views;
using ShedShare.Core.Services;
using ShedShare.Infrastructure;
using ShedShare.Infrastructure.Data;
using ShedShare.Infrastructure.Identity;
using ShedShare.Infrastructure.Storage;

var builder = WebApplication.CreateBuilder(args);

// Requests, errors, logs and SQL timings go to Application Insights (only set in Azure)
if (!string.IsNullOrEmpty(builder.Configuration["APPLICATIONINSIGHTS_CONNECTION_STRING"]))
{
  builder.Services.AddOpenTelemetry().UseAzureMonitor();
}

builder.Services
  .AddControllers(options => options.Filters.Add<FluentValidationFilter>())
  .AddJsonOptions(options =>
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddValidatorsFromAssemblyContaining<Program>();
builder.Services.AddOpenApi();

builder.Services.AddProblemDetails(options =>
  options.CustomizeProblemDetails = context =>
    context.ProblemDetails.Instance ??=
      $"{context.HttpContext.Request.Method} {context.HttpContext.Request.Path}");
builder.Services.AddExceptionHandler<ShedShareExceptionHandler>();

builder.Services.AddAuthorization();
builder.Services
  .AddIdentityApiEndpoints<AppUser>(options =>
  {
    options.User.RequireUniqueEmail = true;
    options.Password.RequiredLength = 8;
  })
  .AddEntityFrameworkStores<ShedShareDbContext>();

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUser, ClaimsCurrentUser>();

builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped<AccessService>();
builder.Services.AddScoped<BookingService>();
builder.Services.AddScoped<WaitlistService>();
builder.Services.AddScoped<SweepService>();
builder.Services.AddScoped<BookingViews>();
builder.Services.AddHostedService<HourlySweep>();

var connectionString = builder.Configuration.GetConnectionString("Default")
  ?? throw new InvalidOperationException(
    "Connection string 'Default' is missing. Set it with dotnet user-secrets.");
var blobConnection = builder.Configuration.GetConnectionString("Blobs")
  ?? throw new InvalidOperationException(
    "Connection string 'Blobs' is missing. Set it with dotnet user-secrets.");
builder.Services.AddInfrastructure(connectionString, blobConnection);

// In Azure the React app is on a different origin (Static Web Apps). Locally Vite proxies, so this is empty.
var allowedOrigins = builder.Configuration["Cors:AllowedOrigins"]
  ?.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries) ?? [];
builder.Services.AddCors(options =>
  options.AddDefaultPolicy(policy => policy.WithOrigins(allowedOrigins).AllowAnyHeader().AllowAnyMethod()));

builder.Services.AddHealthChecks().AddDbContextCheck<ShedShareDbContext>(tags: ["ready"]);

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
  app.MapOpenApi();
}

// Demo data locally, and in Azure when Seed:DemoData is on (so the live demo has something to show)
if (app.Environment.IsDevelopment() || app.Configuration.GetValue<bool>("Seed:DemoData"))
{
  using var scope = app.Services.CreateScope();
  var db = scope.ServiceProvider.GetRequiredService<ShedShareDbContext>();
  var users = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
  await DevSeeder.SeedAsync(db, users);

  if (app.Environment.IsDevelopment())
  {
    var blobs = scope.ServiceProvider.GetRequiredService<BlobServiceClient>();
    await BlobStorageSetup.PrepareForDevelopmentAsync(blobs, "http://localhost:5173");
  }
}

app.UseHttpsRedirection();
app.UseCors();
app.UseAuthentication();
app.UseAuthorization();

// /health: is the process up? (App Service pings this every minute, so it doesn't touch the database)
// /health/ready: can it reach the database? (the deploy smoke test)
app.MapHealthChecks("/health", new HealthCheckOptions { Predicate = _ => false });
app.MapHealthChecks("/health/ready", new HealthCheckOptions { Predicate = check => check.Tags.Contains("ready") });

app.MapGroup("/api/auth").MapIdentityApi<AppUser>().WithTags("Auth");
app.MapControllers().RequireAuthorization();

app.Run();

// Lets the integration tests use WebApplicationFactory<Program>
public partial class Program { }
