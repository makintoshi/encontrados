using EuFuiEncontrado.Mvc.Models;

namespace EuFuiEncontrado.Mvc.ViewModels;

public sealed class CategoryDetailsViewModel
{
    public Category Category { get; init; } = new();
    public IReadOnlyList<Article> Articles { get; init; } = [];
}
