using Abp.AutoMapper;
using STTech.HelpSeek.Roles.Dto;
using STTech.HelpSeek.Web.Models.Common;

namespace STTech.HelpSeek.Web.Models.Roles;

[AutoMapFrom(typeof(GetRoleForEditOutput))]
public class EditRoleModalViewModel : GetRoleForEditOutput, IPermissionsEditViewModel
{
    public bool HasPermission(FlatPermissionDto permission)
    {
        return GrantedPermissionNames.Contains(permission.Name);
    }
}
