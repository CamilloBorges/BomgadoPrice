using Volo.Abp.Modularity;
using Volo.Abp.Domain; // O módulo de domínio geralmente depende de AbpDddDomainModule

namespace BomgadoPrice.Scraper.ImigrantesBebidas.Domain
{
    [DependsOn(
        typeof(AbpDddDomainModule) // Módulos de domínio geralmente dependem deste
    )]
    public class BomgadoPriceScraperImigrantesBebidasDomainModule : AbpModule
    {
        public override void ConfigureServices(ServiceConfigurationContext context)
        {
            // Aqui você pode adicionar configurações específicas para o seu domínio,
            // como registrar repositórios, etc.
        }
    }
}