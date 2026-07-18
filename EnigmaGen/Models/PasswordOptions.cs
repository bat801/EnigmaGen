namespace EnigmaGen.Models;

public class PasswordOptions
{
    public int Length { get; set; } = 16;
    public bool UseLowercase { get; set; } = true;
    public bool UseUppercase { get; set; } = true;
    public bool UseDigits { get; set; } = true;
    public bool UseSpecial { get; set; } = true;
    public bool ExcludeSimilar { get; set; } = false;
    public bool ExcludeAmbiguous { get; set; } = false;
}