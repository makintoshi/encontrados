namespace EuFuiEncontrado.Mvc.Models;

public sealed class AnalyticsEventRequest
{
    public string? EventType { get; set; }
    public string? VisitorId { get; set; }
    public string? Path { get; set; }
    public string? PreviousPath { get; set; }
    public string? ContentId { get; set; }
    public string? ContentTitle { get; set; }
    public string? ReferrerHost { get; set; }
    public string? DeviceType { get; set; }
}
