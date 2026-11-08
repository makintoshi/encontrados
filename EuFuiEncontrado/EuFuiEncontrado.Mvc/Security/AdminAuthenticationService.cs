using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace EuFuiEncontrado.Mvc.Security;

public sealed class AdminAuthenticationService(
    IOptions<AdminCredentialOptions> options,
    IPasswordHasher<AdminAccount> passwordHasher)
{
    private readonly AdminCredentialOptions _credentials = options.Value;

    public bool IsConfigured =>
        !string.IsNullOrWhiteSpace(_credentials.Username) &&
        !string.IsNullOrWhiteSpace(_credentials.PasswordHash);

    public bool Validate(string username, string password)
    {
        if (!IsConfigured ||
            !string.Equals(username, _credentials.Username, StringComparison.Ordinal))
            return false;

        var account = new AdminAccount { Username = _credentials.Username };
        var result = passwordHasher.VerifyHashedPassword(account, _credentials.PasswordHash, password);

        return result is PasswordVerificationResult.Success or PasswordVerificationResult.SuccessRehashNeeded;
    }
}
