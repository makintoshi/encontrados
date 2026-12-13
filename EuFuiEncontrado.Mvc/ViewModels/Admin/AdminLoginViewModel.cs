using System.ComponentModel.DataAnnotations;

namespace EuFuiEncontrado.Mvc.ViewModels.Admin;

public sealed class AdminLoginViewModel
{
    [Required]
    public string Username { get; set; } = string.Empty;

    [Required, DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    public string? ReturnUrl { get; set; }
}
