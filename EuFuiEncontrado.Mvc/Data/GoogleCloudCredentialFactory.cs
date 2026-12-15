
using Google.Apis.Auth.OAuth2;

namespace EuFuiEncontrado.Mvc.Data;

public static class GoogleCloudCredentialFactory
{
    public static GoogleCredential Create()
    {
        var credentialsJson =
            Environment.GetEnvironmentVariable("GOOGLE_CREDENTIALS_JSON");

        if (string.IsNullOrWhiteSpace(credentialsJson))
        {
            // Local ou Cloud Run: utiliza ADC.
            return GoogleCredential.GetApplicationDefault();
        }

        // Heroku: utiliza a Service Account configurada.
        return CredentialFactory
            .FromJson<ServiceAccountCredential>(credentialsJson)
            .ToGoogleCredential();
    }
}
