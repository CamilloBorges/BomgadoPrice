using Volo.Abp.Modularity;

namespace BomgadoPrice;

/* Inherit from this class for your domain layer tests. */
public abstract class BomgadoPriceDomainTestBase<TStartupModule> : BomgadoPriceTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
