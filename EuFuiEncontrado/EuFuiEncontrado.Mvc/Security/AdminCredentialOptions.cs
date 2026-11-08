namespace EuFuiEncontrado.Mvc.Security;

public sealed class AdminCredentialOptions
{
    public const string SectionName = "Admin";
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
}
