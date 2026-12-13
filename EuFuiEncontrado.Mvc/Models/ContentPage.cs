using Google.Cloud.Firestore;

namespace EuFuiEncontrado.Mvc.Models;

[FirestoreData]
public sealed class ContentPage
{
    [FirestoreDocumentId] public string Id { get; set; } = string.Empty;
    [FirestoreProperty("slug")] public string Slug { get; set; } = string.Empty;
    [FirestoreProperty("title")] public string Title { get; set; } = string.Empty;
    [FirestoreProperty("summary")] public string Summary { get; set; } = string.Empty;
    [FirestoreProperty("body")] public string Body { get; set; } = string.Empty;
    [FirestoreProperty("status")] public string Status { get; set; } = ContentStatus.Draft;
    [FirestoreProperty("createdAtUtc")] public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    [FirestoreProperty("updatedAtUtc")] public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
    [FirestoreProperty("publishedAtUtc")] public DateTime? PublishedAtUtc { get; set; }
    [FirestoreProperty("seoTitle")] public string? SeoTitle { get; set; }
    [FirestoreProperty("seoDescription")] public string? SeoDescription { get; set; }
}
