using Google.Cloud.Firestore;
using EuFuiEncontrado.Mvc.Models;

namespace EuFuiEncontrado.Mvc.Repositories;

public sealed class QuestionRepository(FirestoreDb firestoreDb) : IQuestionRepository
{
    public async Task<IReadOnlyList<Question>> GetPublishedFeaturedAsync(CancellationToken cancellationToken = default)
    {
        var snapshot = await firestoreDb.Collection("questions")
            .WhereEqualTo("status", ContentStatus.Published)
            .WhereEqualTo("isFeatured", true)
            .OrderBy("displayOrder")
            .GetSnapshotAsync(cancellationToken);

        return snapshot.Documents.Select(document => document.ConvertTo<Question>()).ToList();
    }

    public async Task<Question?> GetPublishedBySlugAsync(string slug, CancellationToken cancellationToken = default)
    {
        var snapshot = await firestoreDb.Collection("questions")
            .WhereEqualTo("status", ContentStatus.Published)
            .WhereEqualTo("slug", slug)
            .Limit(1)
            .GetSnapshotAsync(cancellationToken);

        var document = snapshot.Documents.FirstOrDefault();
        return document is null ? null : document.ConvertTo<Question>();
    }

    public async Task<IReadOnlyList<Question>> GetAllForAdminAsync(CancellationToken cancellationToken = default)
    {
        var snapshot = await firestoreDb.Collection("questions").OrderBy("displayOrder").GetSnapshotAsync(cancellationToken);
        return snapshot.Documents.Select(document => document.ConvertTo<Question>()).ToList();
    }

    public async Task<Question?> GetByIdAsync(string id, CancellationToken cancellationToken = default)
    {
        var snapshot = await firestoreDb.Collection("questions").Document(id).GetSnapshotAsync(cancellationToken);
        return snapshot.Exists ? snapshot.ConvertTo<Question>() : null;
    }

    public async Task<string> SaveAsync(Question item, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(item.Id)) item.Id = item.Slug;
        await firestoreDb.Collection("questions").Document(item.Id)
            .SetAsync(item, SetOptions.Overwrite, cancellationToken);
        return item.Id;
    }

    public async Task UpdateStatusAsync(string id, string status, CancellationToken cancellationToken = default)
    {
        await firestoreDb.Collection("questions").Document(id).UpdateAsync(
            new Dictionary<string, object> { ["status"] = status }, cancellationToken: cancellationToken);
    }
}
