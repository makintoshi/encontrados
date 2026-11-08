using Microsoft.AspNetCore.Identity;

namespace EuFuiEncontrado.Mvc.Security;

/// <summary>
/// Helper invoked by the one-time command documented in docs/admin-panel.md.
/// Do not expose this through an HTTP endpoint.
/// </summary>
public static class AdminPasswordHashGenerator
{
    public static string Hash(string password) =>
        new PasswordHasher<AdminAccount>().HashPassword(
            new AdminAccount { Username = "admin" }, password);
}
