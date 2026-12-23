using LRentACar.Core;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace LRentACar.Infrastructure;

public static class InfrastructureRegistration
{
    public static IServiceCollection AddRentalInfrastructure(this IServiceCollection services, IConfiguration configuration, string contentRootPath)
    {
        var configuredDirectory = configuration["Data:Directory"];
        var paths = new RentalStoragePaths(Path.GetFullPath(
            string.IsNullOrWhiteSpace(configuredDirectory) ? "App_Data" : configuredDirectory,
            contentRootPath));
        Directory.CreateDirectory(paths.DataDirectory);
        Directory.CreateDirectory(paths.DataProtectionDirectory);

        services.AddSingleton(paths);
        services.AddDataProtection()
            .SetApplicationName("LRentACar")
            .PersistKeysToFileSystem(new DirectoryInfo(paths.DataProtectionDirectory));
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException("Configura ConnectionStrings:DefaultConnection mediante User Secrets o variables de entorno para SQL Server.");
        SqlConnectionStringBuilder connection;
        try { connection = new SqlConnectionStringBuilder(connectionString); }
        catch (ArgumentException)
        {
            throw new InvalidOperationException("ConnectionStrings:DefaultConnection no tiene un formato válido para SQL Server.");
        }
        if (!string.Equals(connection.InitialCatalog, "rentacar", StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("La base de datos configurada debe ser rentacar.");

        services.AddDbContextFactory<RentalsDbContext>(options => options.UseSqlServer(connection.ConnectionString));
        services.TryAddSingleton(TimeProvider.System);
        services.AddSingleton<IPasswordHasher<AdminUser>, PasswordHasher<AdminUser>>();
        services.AddScoped<DatabaseInitializer>();
        services.AddScoped<CatalogSeedImporter>();
        services.AddScoped<AdminAuthenticationService>();
        services.AddSingleton<ImageStorageService>();
        services.AddScoped<RentalCatalogService>();
        services.AddScoped<ICatalogService>(provider => provider.GetRequiredService<RentalCatalogService>());
        services.AddScoped<IAdminCatalogService>(provider => provider.GetRequiredService<RentalCatalogService>());
        services.AddScoped<IReservationService, ReservationService>();
        services.AddScoped<ReservationEmailNotifier>();
        services.AddScoped<IAdminRateCalculatorService, AdminRateCalculatorService>();
        services.AddScoped<IVehicleAvailabilityService, VehicleAvailabilityService>();
        services.AddScoped<IAdminVehicleAvailabilityService, VehicleAvailabilityService>();
        services.AddScoped<IAdminReservationService, AdminReservationService>();
        services.AddScoped<ICustomerService, CustomerService>();
        services.AddScoped<IAdminRentalService, AdminRentalService>();
        services.AddScoped<IRentalPublicLinkService, RentalPublicLinkService>();
        services.AddScoped<IRentalPublicAccessService, RentalPublicAccessService>();
        services.AddScoped<IRentalDocumentService, RentalDocumentService>();
        services.AddScoped<IAdminDashboardService, AdminDashboardService>();
        services.AddScoped<ExploreService>();
        services.AddScoped<ExploreSeedImporter>();
        services.AddScoped<IExploreService>(provider => provider.GetRequiredService<ExploreService>());
        services.AddScoped<IAdminExploreService>(provider => provider.GetRequiredService<ExploreService>());
        return services;
    }
}

public sealed class RentalStoragePaths(string dataDirectory)
{
    public string DataDirectory { get; } = dataDirectory;
    public string DataProtectionDirectory { get; } = Path.Combine(dataDirectory, "keys");
}
