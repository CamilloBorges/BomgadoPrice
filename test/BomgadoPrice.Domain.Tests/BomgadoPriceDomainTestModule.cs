using Volo.Abp.Modularity;

namespace BomgadoPrice;

[DependsOn(
    typeof(BomgadoPriceDomainModule),
    typeof(BomgadoPriceTestBaseModule)
)]
public class BomgadoPriceDomainTestModule : AbpModule
{

}
