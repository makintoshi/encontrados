using EuFuiEncontrado.Mvc.Models;
namespace EuFuiEncontrado.Mvc.Repositories;
public interface ICategoryRepository
{
    Task<IReadOnlyList<Category>> GetPublishedFeaturedAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Category>> GetPublishedAllAsync(CancellationToken cancellationToken = default);
    Task<Category?> GetPublishedBySlugAsync(string slug, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Article>> GetPublishedArticlesAsync(string categoryId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Category>> GetAllForAdminAsync(CancellationToken cancellationToken = default);
    Task<Category?> GetByIdAsync(string id, CancellationToken cancellationToken = default);
    Task<string> SaveAsync(Category category, CancellationToken cancellationToken = default);
    Task UpdateStatusAsync(string id, string status, CancellationToken cancellationToken = default);
}
