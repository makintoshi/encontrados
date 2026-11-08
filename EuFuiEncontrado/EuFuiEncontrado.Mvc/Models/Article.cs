using Google.Cloud.Firestore;

namespace EuFuiEncontrado.Mvc.Models;

[FirestoreData]
public sealed class Article
{
    [FirestoreDocumentId] public string Id { get; set; } = string.Empty;
    [FirestoreProperty("slug")] public string Slug { get; set; } = string.Empty;
    [FirestoreProperty("title")] public string Title { get; set; } = string.Empty;
    [FirestoreProperty("summary")] public string Summary { get; set; } = string.Empty;
    [FirestoreProperty("intro")] public string Intro { get; set; } = string.Empty;
    [FirestoreProperty("body")] public string Body { get; set; } = string.Empty;
    [FirestoreProperty("collectionId")] public string CollectionId { get; set; } = "conhecendo-jesus";
    [FirestoreProperty("collectionOrder")] public int CollectionOrder { get; set; }
    [FirestoreProperty("categoryIds")] public List<string> CategoryIds { get; set; } = [];
    [FirestoreProperty("relatedArticleIds")] public List<string> RelatedArticleIds { get; set; } = [];
    [FirestoreProperty("referenceTexts")] public List<string> ReferenceTexts { get; set; } = [];
    [FirestoreProperty("tags")] public List<string> Tags { get; set; } = [];
    [FirestoreProperty("coverImage")] public string? CoverImage { get; set; }
    [FirestoreProperty("status")] public string Status { get; set; } = ContentStatus.Draft;
    [FirestoreProperty("createdAtUtc")] public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    [FirestoreProperty("updatedAtUtc")] public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
    [FirestoreProperty("publishedAtUtc")] public DateTime? PublishedAtUtc { get; set; }
    [FirestoreProperty("seoTitle")] public string? SeoTitle { get; set; }
    [FirestoreProperty("seoDescription")] public string? SeoDescription { get; set; }
}
