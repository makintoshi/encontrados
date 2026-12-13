using EuFuiEncontrado.Mvc.Models;
using Google.Cloud.Firestore;

namespace EuFuiEncontrado.Mvc.Repositories;

public sealed class AnalyticsRepository(FirestoreDb firestoreDb) : IAnalyticsRepository
{
    private const string CollectionName = "analytics_events";

    public async Task SaveAsync(AnalyticsEvent analyticsEvent, CancellationToken cancellationToken = default)
    {
        var document = firestoreDb.Collection(CollectionName).Document();
        analyticsEvent.Id = document.Id;
        await document.CreateAsync(analyticsEvent, cancellationToken);
    }

    public async Task<IReadOnlyList<AnalyticsEvent>> GetSinceAsync(
        DateTime startUtc, CancellationToken cancellationToken = default)
    {
        var snapshot = await firestoreDb.Collection(CollectionName)
            .WhereGreaterThanOrEqualTo("occurredAtUtc", startUtc)
            .OrderBy("occurredAtUtc")
            .GetSnapshotAsync(cancellationToken);

        return snapshot.Documents
            .Select(document => document.ConvertTo<AnalyticsEvent>())
            .ToList();
    }
}
