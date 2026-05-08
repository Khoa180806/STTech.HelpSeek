using Abp.MultiTenancy;
using STTech.HelpSeek.Authorization.Users;

namespace STTech.HelpSeek.MultiTenancy;

public class Tenant : AbpTenant<User>
{
    public Tenant()
    {
    }

    public Tenant(string tenancyName, string name)
        : base(tenancyName, name)
    {
    }
}
