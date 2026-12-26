using Workora.Application.Memberships.Errors;
using Workora.Application.Memberships.Repositories;
using Workora.Infrastructure.Repositories.Memberships;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Workora.Infrastructure.Data;
using Workora.Application.Admin.Errors;
using Workora.Application.Admin.Repositories;
using Workora.Application.Auth.Errors;
using Workora.Application.Auth.Integrations;
using Workora.Application.Auth.Repositories;
using Workora.Application.Bookings.Repositories;
using Workora.Application.Bookings.Errors;
using Workora.Application.Catalog.Repositories;
using Workora.Application.Content.Repositories;
using Workora.Infrastructure.Integrations.Auth;
using Workora.Infrastructure.Integrations.Admin;
using Workora.Infrastructure.Repositories.Admin;
using Workora.Infrastructure.Repositories.Auth;
using Workora.Infrastructure.Repositories.Bookings;
using Workora.Infrastructure.Repositories.Catalog;
using Workora.Infrastructure.Repositories.Content;

namespace Workora.Infrastructure;

public static class InfrastructureRegistration
{
    public static IServiceCollection AddWorkoraInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Workora");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException("Set the ConnectionStrings__Workora environment variable.");
        }

        services.AddDbContext<ApplicationDbContext>(options => options.UseNpgsql(connectionString,
            postgres => postgres.MigrationsHistoryTable("__ef_migrations_history")));
        services.AddScoped<IAuthRepository, AuthRepository>();
        services.AddScoped<ISessionRepository, SessionRepository>();
        services.AddScoped<IGoogleTransactionRepository, GoogleTransactionRepository>();
        services.AddScoped<CatalogRepository>();
        services.AddScoped<IBranchRepository>(provider => provider.GetRequiredService<CatalogRepository>());
        services.AddScoped<ISpaceRepository>(provider => provider.GetRequiredService<CatalogRepository>());
        services.AddScoped<IMembershipRepository, MembershipRepository>();
        services.AddSingleton<IMembershipConflicts>(provider => provider.GetRequiredService<PostgresConflicts>());
        services.AddScoped<IBookingRepository, BookingRepository>();
        services.AddScoped<IAdminRepository, AdminRepository>();
        services.AddSingleton<IAdminImageStorage, R2ImageStorage>();
        services.AddSingleton<PostgresConflicts>();
        services.AddSingleton<IAccountConflicts>(provider => provider.GetRequiredService<PostgresConflicts>());
        services.AddSingleton<IBookingConflicts>(provider => provider.GetRequiredService<PostgresConflicts>());
        services.AddSingleton<IAdminWriteConflicts>(provider => provider.GetRequiredService<PostgresConflicts>());
        services.AddScoped<IContentRepository, ContentRepository>();

        services.AddSingleton<IPasswordCredentials, PasswordCredentials>();
        services.AddHttpClient<IGoogleIdentityProvider, GoogleIdentityProvider>(client =>
            client.Timeout = TimeSpan.FromSeconds(6))
            .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler { AllowAutoRedirect = false });

        return services;
    }

    public static async Task ApplyWorkoraMigrationsAsync(this IServiceProvider services)
    {
        await using var scope = services.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<ApplicationDbContext>().Database.MigrateAsync();
    }
}
