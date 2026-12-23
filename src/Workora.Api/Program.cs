using Workora.Application.Services;
using Workora.Infrastructure;
using Workora.Web.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddWorkoraWeb();
builder.Services.AddWorkoraInfrastructure(builder.Configuration);
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<SessionService>();
builder.Services.AddScoped<GoogleAuthService>();
builder.Services.AddScoped<PortalCatalogService>();
builder.Services.AddScoped<BookingService>();
builder.Services.AddScoped<PortalContentService>();

var app = builder.Build();
await app.Services.ApplyWorkoraMigrationsAsync();

app.UseWorkoraWeb();
app.MapControllers();
await app.RunAsync();
