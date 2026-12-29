using System.Text.Json.Serialization;
using ShedShare.Api.Auth;
using ShedShare.Api.BackgroundJobs;
using ShedShare.Api.Errors;
using ShedShare.Core.Services;
using ShedShare.Infrastructure;
using ShedShare.Infrastructure.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services
  .AddControllers()
  .AddJsonOptions(options =>
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ShedShareExceptionHandler>();

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUser, HeaderCurrentUser>();

// The real clock. Tests swap in a fake one.
builder.Services.AddSingleton(TimeProvider.System);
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

if (app.Environment.IsDevelopment())
{
  app.MapOpenApi();

  using var scope = app.Services.CreateScope();
  var db = scope.ServiceProvider.GetRequiredService<ShedShareDbContext>();
  await DevSeeder.SeedAsync(db);
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
