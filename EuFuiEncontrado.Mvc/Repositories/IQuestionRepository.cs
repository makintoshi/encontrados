using EuFuiEncontrado.Mvc.Models;
namespace EuFuiEncontrado.Mvc.Repositories;
public interface IQuestionRepository
{
    Task<IReadOnlyList<Question>> GetPublishedFeaturedAsync(CancellationToken cancellationToken = default);
    Task<Question?> GetPublishedBySlugAsync(string slug, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Question>> GetAllForAdminAsync(CancellationToken cancellationToken = default);
    Task<Question?> GetByIdAsync(string id, CancellationToken cancellationToken = default);
    Task<string> SaveAsync(Question question, CancellationToken cancellationToken = default);
    Task UpdateStatusAsync(string id, string status, CancellationToken cancellationToken = default);
}
