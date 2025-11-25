using System;
using System.Collections.Generic;
using System.Text;

namespace BomgadoPrice.Scraper.ImigrantesBebidas.Application.Contracts.DTOs
{
    public class ImigrantesBebidasProductScrapingJobArgsDto
    {
        public string ProductUrl { get; set; } = string.Empty;
        public string SaveImagePath { get; set; } = string.Empty;
    }
}
