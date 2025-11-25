using Volo.Abp.Modularity;
using Volo.Abp.Application; // O módulo de contratos de aplicação geralmente depende de AbpDddApplicationContractsModule

namespace BomgadoPrice.Scraper.ImigrantesBebidas.Application.Contracts
{
    [DependsOn(
        typeof(AbpDddApplicationContractsModule) // Módulos de contratos de aplicação geralmente dependem deste
    )]
    public class BomgadoPriceScraperImigrantesBebidasApplicationContractsModule : AbpModule
    {
        public override void ConfigureServices(ServiceConfigurationContext context)
        {
            // Aqui você pode adicionar configurações específicas para seus contratos,
            // embora geralmente não haja muitas configurações aqui.
        }
    }
}