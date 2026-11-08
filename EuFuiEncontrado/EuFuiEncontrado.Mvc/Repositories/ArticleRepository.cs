using Google.Cloud.Firestore;
using EuFuiEncontrado.Mvc.Models;

namespace EuFuiEncontrado.Mvc.Repositories;

public sealed class ArticleRepository(FirestoreDb firestoreDb) : IArticleRepository
{
    private const string CollectionName = "articles";

    public async Task<IReadOnlyList<Article>> GetPublishedCollectionAsync(string collectionId, CancellationToken cancellationToken = default)
    {
        var query = firestoreDb.Collection(CollectionName)
            .WhereEqualTo("status", ContentStatus.Published)
            .WhereEqualTo("collectionId", collectionId)
            .OrderBy("collectionOrder");

        var snapshot = await query.GetSnapshotAsync(cancellationToken);
        return snapshot.Documents.Select(document => document.ConvertTo<Article>()).ToList();
    }

    public async Task<Article?> GetPublishedBySlugAsync(string slug, CancellationToken cancellationToken = default)
    {
        var snapshot = await firestoreDb.Collection(CollectionName)
            .WhereEqualTo("status", ContentStatus.Published)
            .WhereEqualTo("slug", slug)
            .Limit(1)
            .GetSnapshotAsync(cancellationToken);

        var document = snapshot.Documents.FirstOrDefault();
        return document is null ? null : document.ConvertTo<Article>();
    }

    public async Task<Article?> GetByIdAsync(string id, CancellationToken cancellationToken = default)
    {
        var snapshot = await firestoreDb.Collection(CollectionName).Document(id).GetSnapshotAsync(cancellationToken);
        return snapshot.Exists ? snapshot.ConvertTo<Article>() : null;
    }

    public async Task<IReadOnlyList<Article>> GetAllForAdminAsync(CancellationToken cancellationToken = default)
    {
        var snapshot = await firestoreDb.Collection(CollectionName)
            .OrderBy("title")
            .GetSnapshotAsync(cancellationToken);
        return snapshot.Documents.Select(document => document.ConvertTo<Article>()).ToList();
    }

    public async Task<string> SaveAsync(Article article, CancellationToken cancellationToken = default)
    {
        article.UpdatedAtUtc = DateTime.UtcNow;
        if (string.IsNullOrWhiteSpace(article.Id))
        {
            article.Id = article.Slug;
            article.CreatedAtUtc = DateTime.UtcNow;
            var reference = firestoreDb.Collection(CollectionName).Document(article.Id);
            await reference.SetAsync(article, cancellationToken: cancellationToken);
            return article.Id;
        }

        await firestoreDb.Collection(CollectionName).Document(article.Id)
            .SetAsync(article, SetOptions.Overwrite, cancellationToken);
        return article.Id;
    }

    public async Task UpdateStatusAsync(string id, string status, CancellationToken cancellationToken = default)
    {
        var update = new Dictionary<string, object>
        {
            ["status"] = status,
            ["updatedAtUtc"] = DateTime.UtcNow
        };
        if (status == ContentStatus.Published)
            update["publishedAtUtc"] = DateTime.UtcNow;

        await firestoreDb.Collection(CollectionName).Document(id).UpdateAsync(update, cancellationToken: cancellationToken);
    }

    public async Task<IReadOnlyList<Article>> GetPublishedByIdsAsync(IEnumerable<string> ids, CancellationToken cancellationToken = default)
    {
        var documents = new List<Article>();
        foreach (var id in ids.Where(id => !string.IsNullOrWhiteSpace(id)).Distinct())
        {
            var snapshot = await firestoreDb.Collection(CollectionName).Document(id).GetSnapshotAsync(cancellationToken);
            if (snapshot.Exists)
            {
                var article = snapshot.ConvertTo<Article>();
                if (article.Status == ContentStatus.Published)
                    documents.Add(article);
            }
        }
        return documents;
    }
}
