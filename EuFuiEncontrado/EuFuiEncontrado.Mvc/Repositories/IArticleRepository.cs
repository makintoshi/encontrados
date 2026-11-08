using EuFuiEncontrado.Mvc.Models;

namespace EuFuiEncontrado.Mvc.Repositories;

public interface IArticleRepository
{
    Task<IReadOnlyList<Article>> GetPublishedCollectionAsync(string collectionId, CancellationToken cancellationToken = default);
    Task<Article?> GetPublishedBySlugAsync(string slug, CancellationToken cancellationToken = default);
    Task<Article?> GetByIdAsync(string id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Article>> GetPublishedByIdsAsync(IEnumerable<string> ids, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Article>> GetAllForAdminAsync(CancellationToken cancellationToken = default);
    Task<string> SaveAsync(Article article, CancellationToken cancellationToken = default);
    Task UpdateStatusAsync(string id, string status, CancellationToken cancellationToken = default);
}
