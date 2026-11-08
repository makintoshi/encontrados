using System.ComponentModel.DataAnnotations;
using EuFuiEncontrado.Mvc.Models;

namespace EuFuiEncontrado.Mvc.ViewModels.Admin;

public sealed class CategoryEditViewModel
{
    public string? Id { get; set; }
    [Required, StringLength(100)] public string Name { get; set; } = "";
    [Required, StringLength(120)] public string Slug { get; set; } = "";
    [StringLength(500)] public string Description { get; set; } = "";
    [Range(0, 9999)] public int DisplayOrder { get; set; }
    public string? CoverImage { get; set; }
    public bool IsFeatured { get; set; }
    public List<string> SelectedArticleIds { get; set; } = [];
    public List<ArticleChoiceViewModel> Articles { get; set; } = [];
}
public sealed class QuestionEditViewModel
{
    public string? Id { get; set; }
    [Required, StringLength(240)] public string Text { get; set; } = "";
    [Required, StringLength(120)] public string Slug { get; set; } = "";
    [StringLength(500)] public string? ShortDescription { get; set; }
    [Range(0, 9999)] public int DisplayOrder { get; set; }
    public string? Image { get; set; }
    public bool IsFeatured { get; set; }
    public List<string> SelectedArticleIds { get; set; } = [];
    public List<ArticleChoiceViewModel> Articles { get; set; } = [];
}
public sealed class ArticleChoiceViewModel
{
    public string Id { get; set; } = "";
    public string Title { get; set; } = "";
    public string CollectionId { get; set; } = "";
}
