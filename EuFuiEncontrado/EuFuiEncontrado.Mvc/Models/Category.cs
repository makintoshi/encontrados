using Google.Cloud.Firestore;

namespace EuFuiEncontrado.Mvc.Models;

[FirestoreData]
public sealed class Category
{
    [FirestoreDocumentId] public string Id { get; set; } = string.Empty;
    [FirestoreProperty("slug")] public string Slug { get; set; } = string.Empty;
    [FirestoreProperty("name")] public string Name { get; set; } = string.Empty;
    [FirestoreProperty("description")] public string Description { get; set; } = string.Empty;
    [FirestoreProperty("displayOrder")] public int DisplayOrder { get; set; }
    [FirestoreProperty("coverImage")] public string? CoverImage { get; set; }
    [FirestoreProperty("isFeatured")] public bool IsFeatured { get; set; }
    [FirestoreProperty("status")] public string Status { get; set; } = ContentStatus.Published;
}
