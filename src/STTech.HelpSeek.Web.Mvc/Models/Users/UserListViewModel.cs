using STTech.HelpSeek.Roles.Dto;
using System.Collections.Generic;

namespace STTech.HelpSeek.Web.Models.Users;

public class UserListViewModel
{
    public IReadOnlyList<RoleDto> Roles { get; set; }
}
