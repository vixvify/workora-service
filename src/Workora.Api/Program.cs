using Workora.Infrastructure;
using Workora.Web.Middleware;
using Workora.Application.Auth.Services;
using Workora.Application.Bookings.Services;
using Workora.Application.Catalog.Services;
using Workora.Application.Content.Services;

var builder = WebApplication.CreateBuilder(args);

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
builder.Services.AddScoped<ContentService>();

var app = builder.Build();
await app.Services.ApplyWorkoraMigrationsAsync();

app.UseWorkoraWeb();
app.MapControllers();
await app.RunAsync();
