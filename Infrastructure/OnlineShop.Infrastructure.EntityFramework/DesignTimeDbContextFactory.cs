using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace OnlineShop.Infrastructure.EntityFramework;

public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<OnlineShopDbContext>
{
    public OnlineShopDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<OnlineShopDbContext>();

        optionsBuilder.UseNpgsql(
            "Host=localhost;Port=5433;Database=OnlineShop;Username=postgres;Password=1234");

        return new OnlineShopDbContext(optionsBuilder.Options);
    }
}
