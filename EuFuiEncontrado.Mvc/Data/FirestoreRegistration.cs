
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

            var projectIdFromEnvironment =
                Environment.GetEnvironmentVariable("FIRESTORE_PROJECT_ID");

            if (!string.IsNullOrWhiteSpace(projectIdFromEnvironment))
                options.ProjectId = projectIdFromEnvironment;
        });

        services.AddSingleton<FirestoreDbFactory>();

        services.AddSingleton(provider =>
        {
            var factory = provider.GetRequiredService<FirestoreDbFactory>();
            return factory.Create();
        });

        return services;
    }
}
