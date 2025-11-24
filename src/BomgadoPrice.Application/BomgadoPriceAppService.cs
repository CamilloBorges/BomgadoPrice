using System;
using System.Collections.Generic;
using System.Text;
using BomgadoPrice.Localization;
using Volo.Abp.Application.Services;

namespace BomgadoPrice;

/* Inherit your application services from this class.
 */
public abstract class BomgadoPriceAppService : ApplicationService
{
    protected BomgadoPriceAppService()
    {
        LocalizationResource = typeof(BomgadoPriceResource);
    }
}
