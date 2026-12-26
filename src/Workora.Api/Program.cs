using Workora.Application.Memberships.Services;
using Workora.Infrastructure;
using Workora.Infrastructure.Data;
using Workora.Web.Middleware;
using Workora.Application.Admin.Services;
using Workora.Application.Auth.Services;
using Workora.Application.Bookings.Services;
using Workora.Application.Catalog.Services;
using Workora.Application.Content.Services;

var bootstrapAdmin = args is ["--bootstrap-admin", var email] ? email : null;
if (args.Contains("--bootstrap-admin") && bootstrapAdmin is null)
    throw new ArgumentException("Usage: --bootstrap-admin <existing-account-email>");

var builder = WebApplication.CreateBuilder(bootstrapAdmin is null ? args : []);

builder.Services.AddControllers();
builder.Services.AddWorkoraWeb();
builder.Services.AddWorkoraInfrastructure(builder.Configuration);
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<SessionService>();
builder.Services.AddScoped<GoogleAuthService>();
builder.Services.AddScoped<BranchService>();
builder.Services.AddScoped<SpaceService>();
builder.Services.AddScoped<BookingService>();
builder.Services.AddScoped<MembershipService>();
builder.Services.AddScoped<ContentService>();
builder.Services.AddScoped<AdminImageService>();
builder.Services.AddScoped<AdminCatalogService>();
builder.Services.AddScoped<AdminBookingService>();
builder.Services.AddScoped<AdminOverviewService>();
builder.Services.AddScoped<AdminMembershipService>();

var app = builder.Build();
await app.Services.ApplyWorkoraMigrationsAsync();

if (bootstrapAdmin is not null)
{
    Console.WriteLine(await InitialAdmin.PromoteAsync(app.Services, bootstrapAdmin));
    return;
}

app.UseWorkoraWeb();
app.MapControllers();
await app.RunAsync();
