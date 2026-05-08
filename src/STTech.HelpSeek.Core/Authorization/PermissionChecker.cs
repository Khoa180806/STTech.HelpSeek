using Abp.Authorization;
using STTech.HelpSeek.Authorization.Roles;
using STTech.HelpSeek.Authorization.Users;

namespace STTech.HelpSeek.Authorization;

public class PermissionChecker : PermissionChecker<Role, User>
{
    public PermissionChecker(UserManager userManager)
        : base(userManager)
    {
    }
}
