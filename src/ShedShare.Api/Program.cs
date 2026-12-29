using System.Text.Json.Serialization;
using FluentValidation;
using Microsoft.AspNetCore.Identity;
using ShedShare.Api.Auth;
using ShedShare.Api.BackgroundJobs;
using ShedShare.Api.Errors;
using ShedShare.Api.Validation;
using ShedShare.Core.Services;
using ShedShare.Infrastructure;
using ShedShare.Infrastructure.Data;
using ShedShare.Infrastructure.Identity;

var builder = WebApplication.CreateBuilder(args);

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

// Accounts: Identity stores users in our database and hands out bearer tokens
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
builder.Services.AddHostedService<HourlySweep>();

var connectionString = builder.Configuration.GetConnectionString("Default")
  ?? throw new InvalidOperationException(
    "Connection string 'Default' is missing. Set it with dotnet user-secrets.");
builder.Services.AddInfrastructure(connectionString);

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
  app.MapOpenApi();

  using var scope = app.Services.CreateScope();
  var db = scope.ServiceProvider.GetRequiredService<ShedShareDbContext>();
  var users = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
  await DevSeeder.SeedAsync(db, users);
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

// POST /api/auth/register, /api/auth/login, /api/auth/refresh and more
app.MapGroup("/api/auth").MapIdentityApi<AppUser>().WithTags("Auth");

// Every controller needs a signed-in user
app.MapControllers().RequireAuthorization();

app.Run();

// Lets the integration tests use WebApplicationFactory<Program>
public partial class Program { }
