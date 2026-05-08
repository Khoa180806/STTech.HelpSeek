using STTech.HelpSeek.Roles.Dto;
using System.Collections.Generic;

namespace STTech.HelpSeek.Web.Models.Common;

public interface IPermissionsEditViewModel
{
    List<FlatPermissionDto> Permissions { get; set; }
}