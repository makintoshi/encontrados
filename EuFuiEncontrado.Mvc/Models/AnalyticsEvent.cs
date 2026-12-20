using Google.Cloud.Firestore;

namespace EuFuiEncontrado.Mvc.Models;

[FirestoreData]
public sealed class AnalyticsEvent
{
    [FirestoreDocumentId] public string Id { get; set; } = string.Empty;
    [FirestoreProperty("eventType")] public string EventType { get; set; } = string.Empty;
    [FirestoreProperty("occurredAtUtc")] public DateTime OccurredAtUtc { get; set; }
    [FirestoreProperty("visitorId")] public string VisitorId { get; set; } = string.Empty;
    [FirestoreProperty("path")] public string Path { get; set; } = string.Empty;
    [FirestoreProperty("previousPath")] public string? PreviousPath { get; set; }
    [FirestoreProperty("contentId")] public string? ContentId { get; set; }
    [FirestoreProperty("contentTitle")] public string? ContentTitle { get; set; }
    [FirestoreProperty("referrerHost")] public string? ReferrerHost { get; set; }
    [FirestoreProperty("deviceType")] public string DeviceType { get; set; } = "unknown";
    [FirestoreProperty("journeyId")] public string? JourneyId { get; set; }
    [FirestoreProperty("secondChoiceId")] public string? SecondChoiceId { get; set; }
    [FirestoreProperty("thirdChoiceId")] public string? ThirdChoiceId { get; set; }
}
