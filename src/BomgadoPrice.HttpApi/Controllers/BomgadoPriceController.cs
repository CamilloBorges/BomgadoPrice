using BomgadoPrice.Localization;
using Volo.Abp.AspNetCore.Mvc;

namespace BomgadoPrice.Controllers;

/* Inherit your controllers from this class.
 */
public abstract class BomgadoPriceController : AbpControllerBase
{
    protected BomgadoPriceController()
    {
        LocalizationResource = typeof(BomgadoPriceResource);
    }
}
