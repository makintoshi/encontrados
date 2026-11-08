using EuFuiEncontrado.Mvc.Models;

namespace EuFuiEncontrado.Mvc.Repositories;

public interface IAnalyticsRepository
{
    Task SaveAsync(AnalyticsEvent analyticsEvent, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AnalyticsEvent>> GetSinceAsync(DateTime startUtc, CancellationToken cancellationToken = default);
}
