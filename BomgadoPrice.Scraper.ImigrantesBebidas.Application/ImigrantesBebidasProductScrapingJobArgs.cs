using System;
using System.Collections.Generic;
using System.Text;

namespace BomgadoPrice.Scraper.ImigrantesBebidas.Application
{
    public class ImigrantesBebidasProductScrapingJobArgs
    {
        public string ProductUrl { get; set; }
        public string SaveImagePath { get; set; } // Caminho base para salvar as imagens
    }
}
