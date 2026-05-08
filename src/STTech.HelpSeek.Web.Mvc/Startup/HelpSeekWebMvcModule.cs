using Abp.Modules;
using Abp.Reflection.Extensions;
using STTech.HelpSeek.Configuration;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;

namespace STTech.HelpSeek.Web.Startup;

[DependsOn(typeof(HelpSeekWebCoreModule))]
public class HelpSeekWebMvcModule : AbpModule
{
    private readonly IWebHostEnvironment _env;
    private readonly IConfigurationRoot _appConfiguration;

    public HelpSeekWebMvcModule(IWebHostEnvironment env)
    {
        _env = env;
        _appConfiguration = env.GetAppConfiguration();
    }

    public override void PreInitialize()
    {
        Configuration.Navigation.Providers.Add<HelpSeekNavigationProvider>();
    }

    public override void Initialize()
    {
        IocManager.RegisterAssemblyByConvention(typeof(HelpSeekWebMvcModule).GetAssembly());
    }
}
