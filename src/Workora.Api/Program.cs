using System.Threading.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Workora.Api.Auth;
using Workora.Application.Auth;
using Workora.Application.Repositories;
using Workora.Application.Services;
using Workora.Infrastructure.Data;
using Workora.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("Workora");
if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException("Set the ConnectionStrings__Workora environment variable.");
}

builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddWorkoraAuthentication();
builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseNpgsql(connectionString,
    postgres => postgres.MigrationsHistoryTable("__ef_migrations_history")));
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<IPasswordCredentials, PasswordCredentials>();
builder.Services.AddHttpClient<IGoogleIdentityProvider, GoogleIdentityProvider>(client =>
    client.Timeout = TimeSpan.FromSeconds(6))
    .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler { AllowAutoRedirect = false });
builder.Services.AddScoped<IAuthRepository, AuthRepository>();
builder.Services.AddScoped<IPortalCatalogRepository, PortalCatalogRepository>();
builder.Services.AddSingleton<IPortalContentRepository, PortalContentRepository>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<PortalCatalogService>();
builder.Services.AddScoped<PortalContentService>();
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddPolicy("auth", context => RateLimitPartition.GetSlidingWindowLimiter(
        context.Connection.RemoteIpAddress?.ToString() ?? "unknown", _ => new SlidingWindowRateLimiterOptions
        {
            PermitLimit = 30, Window = TimeSpan.FromMinutes(1), SegmentsPerWindow = 6, QueueLimit = 0
        }));
});

var app = builder.Build();

await using (var scope = app.Services.CreateAsyncScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    await db.Database.MigrateAsync();
}

app.UseExceptionHandler();
app.UseRouting();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
