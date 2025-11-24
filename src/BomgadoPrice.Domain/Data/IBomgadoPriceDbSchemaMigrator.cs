using System.Threading.Tasks;

namespace BomgadoPrice.Data;

public interface IBomgadoPriceDbSchemaMigrator
{
    Task MigrateAsync();
}
