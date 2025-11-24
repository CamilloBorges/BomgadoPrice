using BomgadoPrice.Localization;
using Volo.Abp.AspNetCore.Mvc.UI.RazorPages;

namespace BomgadoPrice.Web.Pages;

/* Inherit your PageModel classes from this class.
 */
public abstract class BomgadoPricePageModel : AbpPageModel
{
    protected BomgadoPricePageModel()
    {
        LocalizationResourceType = typeof(BomgadoPriceResource);
    }
}
