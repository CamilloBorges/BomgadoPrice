using System;
using System.IO;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace BomgadoPrice.EntityFrameworkCore;

/* This class is needed for EF Core console commands
 * (like Add-Migration and Update-Database commands) */
public class BomgadoPriceDbContextFactory : IDesignTimeDbContextFactory<BomgadoPriceDbContext>
{
    public BomgadoPriceDbContext CreateDbContext(string[] args)
    {
        BomgadoPriceEfCoreEntityExtensionMappings.Configure();

        var configuration = BuildConfiguration();

        var builder = new DbContextOptionsBuilder<BomgadoPriceDbContext>()
            .UseSqlServer(configuration.GetConnectionString("Default"));

        return new BomgadoPriceDbContext(builder.Options);
    }

    private static IConfigurationRoot BuildConfiguration()
    {
        var builder = new ConfigurationBuilder()
            .SetBasePath(Path.Combine(Directory.GetCurrentDirectory(), "../BomgadoPrice.DbMigrator/"))
            .AddJsonFile("appsettings.json", optional: false);

        return builder.Build();
    }
}
