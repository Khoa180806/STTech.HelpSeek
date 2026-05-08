using Abp.Application.Services;
using Abp.Application.Services.Dto;
using STTech.HelpSeek.Roles.Dto;
using STTech.HelpSeek.Users.Dto;
using System.Threading.Tasks;

namespace STTech.HelpSeek.Users;

public interface IUserAppService : IAsyncCrudAppService<UserDto, long, PagedUserResultRequestDto, CreateUserDto, UserDto>
{
    Task DeActivate(EntityDto<long> user);
    Task Activate(EntityDto<long> user);
    Task<ListResultDto<RoleDto>> GetRoles();
    Task ChangeLanguage(ChangeUserLanguageDto input);

    Task<bool> ChangePassword(ChangePasswordDto input);
}
