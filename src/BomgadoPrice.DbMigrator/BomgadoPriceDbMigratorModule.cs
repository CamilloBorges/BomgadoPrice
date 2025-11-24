using BomgadoPrice.EntityFrameworkCore;
using Volo.Abp.Autofac;
using Volo.Abp.Modularity;

namespace BomgadoPrice.DbMigrator;

[DependsOn(
    typeof(AbpAutofacModule),
    typeof(BomgadoPriceEntityFrameworkCoreModule),
    typeof(BomgadoPriceApplicationContractsModule)
    )]
public class BomgadoPriceDbMigratorModule : AbpModule
{
}
