using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using BomgadoPrice.Data;
using Volo.Abp.DependencyInjection;

namespace BomgadoPrice.EntityFrameworkCore;

public class EntityFrameworkCoreBomgadoPriceDbSchemaMigrator
    : IBomgadoPriceDbSchemaMigrator, ITransientDependency
{
    private readonly IServiceProvider _serviceProvider;

    public EntityFrameworkCoreBomgadoPriceDbSchemaMigrator(
        IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task MigrateAsync()
    {
        /* We intentionally resolve the BomgadoPriceDbContext
         * from IServiceProvider (instead of directly injecting it)
         * to properly get the connection string of the current tenant in the
         * current scope.
         */

        await _serviceProvider
            .GetRequiredService<BomgadoPriceDbContext>()
            .Database
            .MigrateAsync();
    }
}
