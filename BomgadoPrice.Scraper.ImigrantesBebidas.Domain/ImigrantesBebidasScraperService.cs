using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using HtmlAgilityPack;
using Volo.Abp.Domain.Services; // Para ITransientDependency ou IScopedDependency
using Microsoft.Extensions.Logging;

namespace BomgadoPrice.Scraper.ImigrantesBebidas.Domain
{
    public class ImigrantesBebidasScraperService : DomainService
    {
        private readonly HttpClient _httpClient;
        private const string BaseUrl = "https://www.imigrantesbebidas.com.br";

        public ImigrantesBebidasScraperService(HttpClient httpClient)
        {
            _httpClient = httpClient;
            // Configurações adicionais para o HttpClient, se necessário
            _httpClient.DefaultRequestHeaders.Add("User-Agent", "PricingMonitorBot/1.0 (contact@yourdomain.com)");
        }

        public async Task<ScrapedProductData> ScrapeProductPageAsync(string productUrl)
        {
            Logger.LogInformation($"Iniciando scraping para URL: {productUrl}");
            var scrapedData = new ScrapedProductData { ProductUrl = productUrl };

            try
            {
                string htmlContent = await _httpClient.GetStringAsync(productUrl);
                HtmlDocument htmlDocument = new HtmlDocument();
                htmlDocument.LoadHtml(htmlContent);

                // Extração do EAN
                // Seletor XPath para a descrição do produto (verifique no HTML atual do site)
                HtmlNode descriptionNode = htmlDocument.DocumentNode.SelectSingleNode("//div[@class='product-description']");
                if (descriptionNode != null)
                {
                    Match eanMatch = Regex.Match(descriptionNode.InnerText, @"EAN:\s*(\d{13})");
                    if (eanMatch.Success)
                    {
                        scrapedData.Ean = eanMatch.Groups[1].Value;
                        Logger.LogInformation($"EAN encontrado: {scrapedData.Ean}");
                    }
                    else
                    {
                        Logger.LogWarning("EAN não encontrado na descrição do produto.");
                    }
                }
                else
                {
                    Logger.LogWarning("Elemento de descrição do produto não encontrado.");
                }

                // Extração e URLs das Imagens
                // Seletor XPath para as imagens (verifique no HTML atual do site)
                HtmlNodeCollection imgNodes = htmlDocument.DocumentNode.SelectNodes("//div[@class='product-image-gallery']//img");
                if (imgNodes != null && imgNodes.Any())
                {
                    int sequence = 1;
                    foreach (HtmlNode imgNode in imgNodes)
                    {
                        string imgSrc = imgNode.GetAttributeValue("src", "");
                        if (string.IsNullOrEmpty(imgSrc))
                        {
                            imgSrc = imgNode.GetAttributeValue("data-src", ""); // Para lazy loading
                        }

                        if (!string.IsNullOrEmpty(imgSrc))
                        {
                            Uri imageUrl = new Uri(new Uri(BaseUrl), imgSrc);
                            scrapedData.ImageUrls.Add(new ScrapedProductImage { Url = imageUrl.AbsoluteUri, Sequence = sequence++ });
                        }
                    }
                    Logger.LogInformation($"Encontradas {scrapedData.ImageUrls.Count} URLs de imagens.");
                }
                else
                {
                    Logger.LogWarning("Nenhuma imagem de produto encontrada com o seletor especificado.");
                }
            }
            catch (HttpRequestException httpEx)
            {
                Logger.LogError(httpEx, $"Erro HTTP ao acessar {productUrl}: {httpEx.Message}");
                throw; // Re-lançar para que o job possa tratar ou registrar a falha
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, $"Ocorreu um erro inesperado ao processar {productUrl}: {ex.Message}");
                throw; // Re-lançar
            }

            return scrapedData;
        }
    }

    // DTO para os dados raspados
    public class ScrapedProductData
    {
        public string ProductUrl { get; set; } = string.Empty; // Inicializa com string vazia
        public string? Ean { get; set; } // Marca como anulável, pois pode não ser encontrado
        public List<ScrapedProductImage> ImageUrls { get; set; } = new List<ScrapedProductImage>();
    }

    public class ScrapedProductImage
    {
        public string Url { get; set; } = string.Empty; // Inicializa com string vazia
        public int Sequence { get; set; } // 1 para a imagem principal
    }
}