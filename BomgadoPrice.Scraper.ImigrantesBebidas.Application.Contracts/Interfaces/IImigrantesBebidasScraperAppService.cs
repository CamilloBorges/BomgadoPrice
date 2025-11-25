using BomgadoPrice.Scraper.ImigrantesBebidas.Application.Contracts.DTOs;
using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.Application.Services;

namespace BomgadoPrice.Scraper.ImigrantesBebidas.Application.Contracts.Interfaces
{
    public interface IImigrantesBebidasScraperAppService : IApplicationService
    {
        // Exemplo: Método para agendar um scraping manualmente
        Task ScheduleScrapingAsync(ImigrantesBebidasProductScrapingJobArgsDto input);

        // Exemplo: Método para obter os últimos dados raspados de um produto (se você tiver persistência)
        // Task<ScrapedProductDataDto> GetLatestScrapedDataAsync(string productUrl);
    }
}
