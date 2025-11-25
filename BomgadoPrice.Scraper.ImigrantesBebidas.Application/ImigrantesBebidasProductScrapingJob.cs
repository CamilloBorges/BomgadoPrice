using System.Threading.Tasks;
using Quartz;
using Volo.Abp.DependencyInjection;
using Microsoft.Extensions.Logging;
using BomgadoPrice.Scraper.ImigrantesBebidas.Domain; // Para o ScrapedProductData
using System.IO; // Para salvar imagens
using System.Net.Http; // Para baixar imagens

namespace BomgadoPrice.Scraper.ImigrantesBebidas.Application
{
    // Argumentos que serão passados para o Job
    public class ImigrantesBebidasProductScrapingJobArgs
    {
        public string ProductUrl { get; set; }
        public string SaveImagePath { get; set; } // Caminho base para salvar as imagens
    }

    // O Job do Quartz
    public class ImigrantesBebidasProductScrapingJob : IJob, ITransientDependency // ITransientDependency para injeção de dependência do ABP
    {
        private readonly ImigrantesBebidasScraperService _scraperService;
        private readonly ILogger<ImigrantesBebidasProductScrapingJob> _logger;
        private readonly HttpClient _httpClient; // Para baixar as imagens

        // O construtor injeta os serviços necessários
        public ImigrantesBebidasProductScrapingJob(
            ImigrantesBebidasScraperService scraperService,
            ILogger<ImigrantesBebidasProductScrapingJob> logger,
            HttpClient httpClient) // Injetar HttpClient para download de imagens
        {
            _scraperService = scraperService;
            _logger = logger;
            _httpClient = httpClient;
        }

        public async Task Execute(IJobExecutionContext context)
        {
            // Obter os argumentos passados para o Job
            var args = context.JobDetail.JobDataMap.Get("Args") as ImigrantesBebidasProductScrapingJobArgs;

            if (args == null || string.IsNullOrEmpty(args.ProductUrl))
            {
                _logger.LogError("ImigrantesBebidasProductScrapingJob: Argumentos inválidos ou URL do produto ausente.");
                return;
            }

            _logger.LogInformation($"Executando job de scraping para URL: {args.ProductUrl}");

            try
            {
                var scrapedData = await _scraperService.ScrapeProductPageAsync(args.ProductUrl);

                if (!string.IsNullOrEmpty(scrapedData.Ean))
                {
                    _logger.LogInformation($"EAN {scrapedData.Ean} encontrado para {args.ProductUrl}.");

                    // Lógica para salvar as imagens
                    if (scrapedData.ImageUrls.Any())
                    {
                        string imageSaveDirectory = Path.Combine(args.SaveImagePath, scrapedData.Ean);
                        Directory.CreateDirectory(imageSaveDirectory); // Garante que o diretório exista

                        foreach (var img in scrapedData.ImageUrls.OrderBy(i => i.Sequence))
                        {
                            string fileName = $"{scrapedData.Ean}_{img.Sequence}.jpg"; // Assumindo JPG
                            string savePath = Path.Combine(imageSaveDirectory, fileName);

                            try
                            {
                                _logger.LogInformation($"Baixando imagem {img.Sequence} de {img.Url} para {savePath}");
                                byte[] imageData = await _httpClient.GetByteArrayAsync(img.Url);
                                await File.WriteAllBytesAsync(savePath, imageData);
                                _logger.LogInformation($"Imagem salva: {fileName}");
                            }
                            catch (Exception imgEx)
                            {
                                _logger.LogError(imgEx, $"Erro ao baixar ou salvar imagem {img.Url} para EAN {scrapedData.Ean}: {imgEx.Message}");
                            }
                        }
                    }
                    else
                    {
                        _logger.LogWarning($"Nenhuma URL de imagem para EAN {scrapedData.Ean} em {args.ProductUrl}.");
                    }

                    // Aqui você também pode persistir o EAN e outras informações no seu banco de dados
                    // Ex: await _productRepository.UpdateEanAsync(scrapedData.ProductUrl, scrapedData.Ean);
                }
                else
                {
                    _logger.LogWarning($"Nenhum EAN encontrado para {args.ProductUrl}. Imagens não serão salvas com nome EAN.");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Falha na execução do job de scraping para URL {args.ProductUrl}.");
                // O Quartz pode tentar novamente se configurado com RetryCount
            }
        }
    }
}