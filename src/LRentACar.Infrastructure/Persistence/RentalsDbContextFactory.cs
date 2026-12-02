using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace LRentACar.Infrastructure;

// Tooling only: generating migrations does not require runtime secrets or a live server.
public sealed class RentalsDbContextFactory : IDesignTimeDbContextFactory<RentalsDbContext>
{
    public RentalsDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<RentalsDbContext>()
            .UseSqlServer("Server=localhost;Database=rentacar;Integrated Security=True;TrustServerCertificate=True")
            .Options;
        return new RentalsDbContext(options);
    }
}
