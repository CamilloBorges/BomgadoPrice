using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;

namespace BomgadoPrice.Data;

/* This is used if database provider does't define
 * IBomgadoPriceDbSchemaMigrator implementation.
 */
public class NullBomgadoPriceDbSchemaMigrator : IBomgadoPriceDbSchemaMigrator, ITransientDependency
{
    public Task MigrateAsync()
    {
        return Task.CompletedTask;
    }
}
