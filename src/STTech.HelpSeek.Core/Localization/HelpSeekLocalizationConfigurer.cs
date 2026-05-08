using Abp.Configuration.Startup;
using Abp.Localization.Dictionaries;
using Abp.Localization.Dictionaries.Xml;
using Abp.Reflection.Extensions;

namespace STTech.HelpSeek.Localization;

public static class HelpSeekLocalizationConfigurer
{
    public static void Configure(ILocalizationConfiguration localizationConfiguration)
    {
        localizationConfiguration.Sources.Add(
            new DictionaryBasedLocalizationSource(HelpSeekConsts.LocalizationSourceName,
                new XmlEmbeddedFileLocalizationDictionaryProvider(
                    typeof(HelpSeekLocalizationConfigurer).GetAssembly(),
                    "STTech.HelpSeek.Localization.SourceFiles"
                )
            )
        );
    }
}
