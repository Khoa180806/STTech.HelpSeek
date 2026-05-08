using System.ComponentModel.DataAnnotations;

namespace STTech.HelpSeek.Configuration.Dto;

public class ChangeUiThemeInput
{
    [Required]
    [StringLength(32)]
    public string Theme { get; set; }
}
