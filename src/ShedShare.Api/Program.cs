using System.Text.Json.Serialization;
using FluentValidation;
using ShedShare.Api.Auth;
using ShedShare.Api.BackgroundJobs;
using ShedShare.Api.Errors;
using ShedShare.Api.Validation;
using ShedShare.Core.Services;
using ShedShare.Infrastructure;
using ShedShare.Infrastructure.Data;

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

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUser, HeaderCurrentUser>();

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
app.UseStatusCodePages(); // empty 404s and 405s get a ProblemDetails body too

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

// Lets the integration tests use WebApplicationFactory<Program>
public partial class Program { }
