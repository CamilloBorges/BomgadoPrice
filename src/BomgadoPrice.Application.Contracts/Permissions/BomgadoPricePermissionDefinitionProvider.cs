using BomgadoPrice.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;

namespace BomgadoPrice.Permissions;

public class BomgadoPricePermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var myGroup = context.AddGroup(BomgadoPricePermissions.GroupName);
        //Define your own permissions here. Example:
        //myGroup.AddPermission(BomgadoPricePermissions.MyPermission1, L("Permission:MyPermission1"));
        myGroup.AddPermission("SilkierQuartz", L("Permission:SilkierQuartz"));
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<BomgadoPriceResource>(name);
    }
}
