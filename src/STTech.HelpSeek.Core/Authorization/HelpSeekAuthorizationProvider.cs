using Abp.Authorization;
using Abp.Localization;
using Abp.MultiTenancy;

namespace STTech.HelpSeek.Authorization;

public class HelpSeekAuthorizationProvider : AuthorizationProvider
{
    public override void SetPermissions(IPermissionDefinitionContext context)
    {
        context.CreatePermission(PermissionNames.Pages_Users, L("Users"));
        context.CreatePermission(PermissionNames.Pages_Users_Activation, L("UsersActivation"));
        context.CreatePermission(PermissionNames.Pages_Roles, L("Roles"));
        context.CreatePermission(PermissionNames.Pages_Tenants, L("Tenants"), multiTenancySides: MultiTenancySides.Host);

        var supportTickets = context.CreatePermission(PermissionNames.Pages_SupportTickets, L("SupportTickets"));
        supportTickets.CreateChildPermission(PermissionNames.Pages_SupportTickets_Create, L("CreateSupportTicket"));
        supportTickets.CreateChildPermission(PermissionNames.Pages_SupportTickets_Edit, L("EditSupportTicket"));
        supportTickets.CreateChildPermission(PermissionNames.Pages_SupportTickets_Delete, L("DeleteSupportTicket"));
    }

    private static ILocalizableString L(string name)
    {
        return new LocalizableString(name, HelpSeekConsts.LocalizationSourceName);
    }
}
