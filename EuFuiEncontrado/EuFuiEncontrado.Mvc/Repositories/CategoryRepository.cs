using Google.Cloud.Firestore;
using EuFuiEncontrado.Mvc.Models;

namespace EuFuiEncontrado.Mvc.Repositories;

public sealed class CategoryRepository(FirestoreDb firestoreDb) : ICategoryRepository
{
    public async Task<IReadOnlyList<Category>> GetPublishedFeaturedAsync(CancellationToken cancellationToken = default)
    {
        var snapshot = await firestoreDb.Collection("categories")
            .WhereEqualTo("status", ContentStatus.Published)
            .GetSnapshotAsync(cancellationToken);

        return snapshot.Documents
            .Select(document => document.ConvertTo<Category>())
            .Where(category => category.IsFeatured)
            .OrderBy(category => category.DisplayOrder)
            .ToList();
    }

    public async Task<IReadOnlyList<Category>> GetPublishedAllAsync(CancellationToken cancellationToken = default)
    {
        var snapshot = await firestoreDb.Collection("categories")
            .WhereEqualTo("status", ContentStatus.Published)
            .GetSnapshotAsync(cancellationToken);

        return snapshot.Documents
            .Select(document => document.ConvertTo<Category>())
            .OrderBy(category => category.DisplayOrder)
            .ToList();
    }

    public async Task<Category?> GetPublishedBySlugAsync(string slug, CancellationToken cancellationToken = default)
    {
        var snapshot = await firestoreDb.Collection("categories")
            .WhereEqualTo("status", ContentStatus.Published)
            .WhereEqualTo("slug", slug)
            .Limit(1)
            .GetSnapshotAsync(cancellationToken);

        var document = snapshot.Documents.FirstOrDefault();
        return document is null ? null : document.ConvertTo<Category>();
    }

    public async Task<IReadOnlyList<Article>> GetPublishedArticlesAsync(
        string categoryId, CancellationToken cancellationToken = default)
    {
        // Firestore array-contains: Article.CategoryIds inclui o ID da categoria.
        var snapshot = await firestoreDb.Collection("articles")
            .WhereEqualTo("status", ContentStatus.Published)
            .WhereArrayContains("categoryIds", categoryId)
            .OrderBy("title")
            .GetSnapshotAsync(cancellationToken);

        return snapshot.Documents.Select(document => document.ConvertTo<Article>()).ToList();
    }

    public async Task<IReadOnlyList<Category>> GetAllForAdminAsync(CancellationToken cancellationToken = default)
    {
        var snapshot = await firestoreDb.Collection("categories").OrderBy("name").GetSnapshotAsync(cancellationToken);
        return snapshot.Documents.Select(document => document.ConvertTo<Category>()).ToList();
    }

    public async Task<Category?> GetByIdAsync(string id, CancellationToken cancellationToken = default)
    {
        var snapshot = await firestoreDb.Collection("categories").Document(id).GetSnapshotAsync(cancellationToken);
        return snapshot.Exists ? snapshot.ConvertTo<Category>() : null;
    }

    public async Task<string> SaveAsync(Category item, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(item.Id)) item.Id = item.Slug;
        await firestoreDb.Collection("categories").Document(item.Id)
            .SetAsync(item, SetOptions.Overwrite, cancellationToken);
        return item.Id;
    }

    public async Task UpdateStatusAsync(string id, string status, CancellationToken cancellationToken = default)
    {
        await firestoreDb.Collection("categories").Document(id).UpdateAsync(
            new Dictionary<string, object> { ["status"] = status }, cancellationToken: cancellationToken);
    }
}
