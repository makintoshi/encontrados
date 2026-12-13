using Google.Cloud.Firestore;

namespace EuFuiEncontrado.Mvc.Models;

[FirestoreData]
public sealed class Question
{
    [FirestoreDocumentId] public string Id { get; set; } = string.Empty;
    [FirestoreProperty("slug")] public string Slug { get; set; } = string.Empty;
    [FirestoreProperty("text")] public string Text { get; set; } = string.Empty;
    [FirestoreProperty("shortDescription")] public string? ShortDescription { get; set; }
    [FirestoreProperty("recommendedArticleIds")] public List<string> RecommendedArticleIds { get; set; } = [];
    [FirestoreProperty("displayOrder")] public int DisplayOrder { get; set; }
    [FirestoreProperty("image")] public string? Image { get; set; }
    [FirestoreProperty("isFeatured")] public bool IsFeatured { get; set; }
    [FirestoreProperty("status")] public string Status { get; set; } = ContentStatus.Published;
}
