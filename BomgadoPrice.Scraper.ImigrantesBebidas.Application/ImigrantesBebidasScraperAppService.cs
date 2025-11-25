using BomgadoPrice.Scraper.ImigrantesBebidas.Application.Contracts; // Para a interface e DTOs
using BomgadoPrice.Scraper.ImigrantesBebidas.Application.Contracts.DTOs;
using BomgadoPrice.Scraper.ImigrantesBebidas.Application.Contracts.Interfaces;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;
using Volo.Abp.BackgroundJobs;
using Volo.Abp.BackgroundJobs.Quartz; // Para IBackgroundJobManager

namespace BomgadoPrice.Scraper.ImigrantesBebidas.Application
{
    public class ImigrantesBebidasScraperAppService : ApplicationService, IImigrantesBebidasScraperAppService
    {
        private readonly IBackgroundJobManager _backgroundJobManager;

        public ImigrantesBebidasScraperAppService(IBackgroundJobManager backgroundJobManager)
        {
            _backgroundJobManager = backgroundJobManager;
        }

        public async Task ScheduleScrapingAsync(ImigrantesBebidasProductScrapingJobArgsDto input)
        {
            // Enfileira o job do Quartz usando o BackgroundJobManager do ABP
            await _backgroundJobManager.EnqueueAsync(
                new ImigrantesBebidasProductScrapingJobArgs
                {
                    ProductUrl = input.ProductUrl,
                    SaveImagePath = input.SaveImagePath
                }
            );
            Logger.LogInformation($"Scraping para {input.ProductUrl} agendado com sucesso.");
        }
    }
}