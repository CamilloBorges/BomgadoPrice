using Volo.Abp.Modularity;

namespace BomgadoPrice;

public abstract class BomgadoPriceApplicationTestBase<TStartupModule> : BomgadoPriceTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
