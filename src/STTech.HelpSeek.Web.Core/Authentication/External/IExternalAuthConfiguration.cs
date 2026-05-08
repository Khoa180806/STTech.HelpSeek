using System.Collections.Generic;

namespace STTech.HelpSeek.Authentication.External
{
    public interface IExternalAuthConfiguration
    {
        List<ExternalLoginProviderInfo> Providers { get; }
    }
}
