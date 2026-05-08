using System.ComponentModel.DataAnnotations;

namespace STTech.HelpSeek.Users.Dto;

public class ChangeUserLanguageDto
{
    [Required]
    public string LanguageName { get; set; }
}