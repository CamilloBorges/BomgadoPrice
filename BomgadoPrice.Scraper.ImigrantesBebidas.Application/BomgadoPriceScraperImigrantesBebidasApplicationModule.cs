using Volo.Abp.Application;
using Volo.Abp.Modularity;
using Volo.Abp.BackgroundJobs.Quartz; // Necessário para o Job do Quartz

namespace BomgadoPrice.Scraper.ImigrantesBebidas.Application
{
    [DependsOn(
        typeof(BomgadoPriceScraperImigrantesBebidasDomainModule), // Depende do módulo de domínio
        typeof(BomgadoPriceScraperImigrantesBebidasApplicationContractsModule), // Depende dos contratos
        typeof(AbpDddApplicationModule),
        typeof(AbpBackgroundJobsQuartzModule) // Adicione esta dependência
    )]
    public class BomgadoPriceScraperImigrantesBebidasApplicationModule : AbpModule
    {
        public override void ConfigureServices(ServiceConfigurationContext context)
        {
            // Configurações específicas para este módulo, se houver
        }
    }
}