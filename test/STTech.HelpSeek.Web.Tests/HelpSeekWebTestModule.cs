using Abp.AspNetCore;
using Abp.AspNetCore.TestBase;
using Abp.Modules;
using Abp.Reflection.Extensions;
using STTech.HelpSeek.EntityFrameworkCore;
using STTech.HelpSeek.Web.Startup;
using Microsoft.AspNetCore.Mvc.ApplicationParts;

namespace STTech.HelpSeek.Web.Tests;

[DependsOn(
    typeof(HelpSeekWebMvcModule),
    typeof(AbpAspNetCoreTestBaseModule)
)]
public class HelpSeekWebTestModule : AbpModule
{
    public HelpSeekWebTestModule(HelpSeekEntityFrameworkModule abpProjectNameEntityFrameworkModule)
    {
        abpProjectNameEntityFrameworkModule.SkipDbContextRegistration = true;
    }

    public override void PreInitialize()
    {
        Configuration.UnitOfWork.IsTransactional = false; //EF Core InMemory DB does not support transactions.
    }

    public override void Initialize()
    {
        IocManager.RegisterAssemblyByConvention(typeof(HelpSeekWebTestModule).GetAssembly());
    }

    public override void PostInitialize()
    {
        IocManager.Resolve<ApplicationPartManager>()
            .AddApplicationPartsIfNotAddedBefore(typeof(HelpSeekWebMvcModule).Assembly);
    }
}