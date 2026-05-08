using Abp.Modules;
using Abp.Reflection.Extensions;
using STTech.HelpSeek.Configuration;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;

namespace STTech.HelpSeek.Web.Host.Startup
{
    [DependsOn(
       typeof(HelpSeekWebCoreModule))]
    public class HelpSeekWebHostModule : AbpModule
    {
        private readonly IWebHostEnvironment _env;
        private readonly IConfigurationRoot _appConfiguration;

        public HelpSeekWebHostModule(IWebHostEnvironment env)
        {
            _env = env;
            _appConfiguration = env.GetAppConfiguration();
        }

        public override void Initialize()
        {
            IocManager.RegisterAssemblyByConvention(typeof(HelpSeekWebHostModule).GetAssembly());
        }
    }
}
