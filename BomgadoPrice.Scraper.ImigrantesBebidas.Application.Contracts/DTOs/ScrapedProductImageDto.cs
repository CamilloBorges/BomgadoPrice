using System;
using System.Collections.Generic;
using System.Text;

namespace BomgadoPrice.Scraper.ImigrantesBebidas.Application.Contracts.DTOs
{
    public class ScrapedProductImageDto // Renomeado para Dto para clareza
    {
        public string Url { get; set; } = string.Empty;
        public int Sequence { get; set; } // 1 para a imagem principal
    }
}
