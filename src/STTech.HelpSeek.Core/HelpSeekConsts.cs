using STTech.HelpSeek.Debugging;

namespace STTech.HelpSeek;

public class HelpSeekConsts
{
    public const string LocalizationSourceName = "HelpSeek";

    public const string ConnectionStringName = "Default";

    public const bool MultiTenancyEnabled = true;


    /// <summary>
    /// Default pass phrase for SimpleStringCipher decrypt/encrypt operations
    /// </summary>
    public static readonly string DefaultPassPhrase =
        DebugHelper.IsDebug ? "gsKxGZ012HLL3MI5" : "1fd391e28edc423faa7cafbd9e75577f";
}
