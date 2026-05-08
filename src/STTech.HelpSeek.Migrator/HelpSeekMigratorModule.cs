using Abp.Events.Bus;
using Abp.Modules;
using Abp.Reflection.Extensions;
using STTech.HelpSeek.Configuration;
using STTech.HelpSeek.EntityFrameworkCore;
using STTech.HelpSeek.Migrator.DependencyInjection;
using Castle.MicroKernel.Registration;
using Microsoft.Extensions.Configuration;

namespace STTech.HelpSeek.Migrator;

[DependsOn(typeof(HelpSeekEntityFrameworkModule))]
public class HelpSeekMigratorModule : AbpModule
{
    private readonly IConfigurationRoot _appConfiguration;

    public HelpSeekMigratorModule(HelpSeekEntityFrameworkModule abpProjectNameEntityFrameworkModule)
    {
        abpProjectNameEntityFrameworkModule.SkipDbSeed = true;

        _appConfiguration = AppConfigurations.Get(
            typeof(HelpSeekMigratorModule).GetAssembly().GetDirectoryPathOrNull()
        );
    }

    public override void PreInitialize()
    {
        Configuration.DefaultNameOrConnectionString = _appConfiguration.GetConnectionString(
            HelpSeekConsts.ConnectionStringName
        );

        Configuration.BackgroundJobs.IsJobExecutionEnabled = false;
        Configuration.ReplaceService(
            typeof(IEventBus),
            () => IocManager.IocContainer.Register(
                Component.For<IEventBus>().Instance(NullEventBus.Instance)
            )
        );
    }

    public override void Initialize()
    {
        IocManager.RegisterAssemblyByConvention(typeof(HelpSeekMigratorModule).GetAssembly());
        ServiceCollectionRegistrar.Register(IocManager);
    }
}
