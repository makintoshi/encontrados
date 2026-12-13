using Google.Cloud.Firestore;
using Microsoft.Extensions.Options;

namespace EuFuiEncontrado.Mvc.Data;

public static class FirestoreRegistration
{
    public static IServiceCollection AddFirestore(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<FirestoreOptions>(options =>
        {
            configuration.GetSection(FirestoreOptions.SectionName).Bind(options);

            var projectIdFromEnvironment = Environment.GetEnvironmentVariable("FIRESTORE_PROJECT_ID");
            if (!string.IsNullOrWhiteSpace(projectIdFromEnvironment))
                options.ProjectId = projectIdFromEnvironment;
        });

        services.AddSingleton(provider =>
        {
            var options = provider.GetRequiredService<IOptions<FirestoreOptions>>().Value;
            if (string.IsNullOrWhiteSpace(options.ProjectId))
                throw new InvalidOperationException(
                    "Defina Firestore:ProjectId ou a variável FIRESTORE_PROJECT_ID.");

            return FirestoreDb.Create(options.ProjectId);
        });

        return services;
    }
}
