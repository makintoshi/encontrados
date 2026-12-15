using Google.Cloud.Firestore;
using Microsoft.Extensions.Options;

namespace EuFuiEncontrado.Mvc.Data;

/// <summary>
/// Cria o cliente Firestore usando Application Default Credentials.
/// Em Cloud Run, use a service account vinculada ao serviço.
/// Localmente, configure ADC ou GOOGLE_APPLICATION_CREDENTIALS.
/// </summary>
public sealed class FirestoreDbFactory
{
    private readonly FirestoreOptions _options;

    public FirestoreDbFactory(IOptions<FirestoreOptions> options)
    {
        _options = options.Value;

        if (string.IsNullOrWhiteSpace(_options.ProjectId))
            throw new InvalidOperationException(
                "Configure Firestore:ProjectId no appsettings ou FIRESTORE_PROJECT_ID.");
    }

    public FirestoreDb Create()
    {
        var builder = new FirestoreDbBuilder
        {
            ProjectId = _options.ProjectId,
            GoogleCredential = GoogleCloudCredentialFactory.Create()
        };

        return builder.Build();
    }
}