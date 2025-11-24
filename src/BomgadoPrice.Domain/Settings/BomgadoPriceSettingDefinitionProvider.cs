using Volo.Abp.Settings;

namespace BomgadoPrice.Settings;

public class BomgadoPriceSettingDefinitionProvider : SettingDefinitionProvider
{
    public override void Define(ISettingDefinitionContext context)
    {
        //Define your own settings here. Example:
        //context.Add(new SettingDefinition(BomgadoPriceSettings.MySetting1));
    }
}
