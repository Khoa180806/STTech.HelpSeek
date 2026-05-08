using Abp.Application.Features;
using Abp.Domain.Repositories;
using Abp.MultiTenancy;
using STTech.HelpSeek.Authorization.Users;
using STTech.HelpSeek.Editions;

namespace STTech.HelpSeek.MultiTenancy;

public class TenantManager : AbpTenantManager<Tenant, User>
{
    public TenantManager(
        IRepository<Tenant> tenantRepository,
        IRepository<TenantFeatureSetting, long> tenantFeatureRepository,
        EditionManager editionManager,
        IAbpZeroFeatureValueStore featureValueStore)
        : base(
            tenantRepository,
            tenantFeatureRepository,
            editionManager,
            featureValueStore)
    {
    }
}
