using System;
using System.Collections.Generic;
using System.Text;

namespace BomgadoPrice.Scraper.ImigrantesBebidas.Application.Contracts.DTOs
{
    public class ScrapedProductDataDto // Renomeado para Dto para clareza
    {
        public string ProductUrl { get; set; } = string.Empty;
        public string? Ean { get; set; }
        public List<ScrapedProductImageDto> ImageUrls { get; set; } = new List<ScrapedProductImageDto>();
        // Adicione outras propriedades que você possa raspar, como nome, preço, etc.
        public string? ProductName { get; set; }
        public decimal? Price { get; set; }
    }
}
