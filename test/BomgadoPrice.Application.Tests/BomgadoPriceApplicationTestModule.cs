using Volo.Abp.Modularity;

namespace BomgadoPrice;

[DependsOn(
    typeof(BomgadoPriceApplicationModule),
    typeof(BomgadoPriceDomainTestModule)
)]
public class BomgadoPriceApplicationTestModule : AbpModule
{

}
