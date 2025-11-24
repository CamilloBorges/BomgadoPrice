using Microsoft.Extensions.Localization;
using BomgadoPrice.Localization;
using Volo.Abp.Ui.Branding;
using Volo.Abp.DependencyInjection;

namespace BomgadoPrice.Web;

[Dependency(ReplaceServices = true)]
public class BomgadoPriceBrandingProvider : DefaultBrandingProvider
{
    private IStringLocalizer<BomgadoPriceResource> _localizer;

    public BomgadoPriceBrandingProvider(IStringLocalizer<BomgadoPriceResource> localizer)
    {
        _localizer = localizer;
    }

    public override string AppName => _localizer["AppName"];
}
