using System.ComponentModel.DataAnnotations;

namespace EuFuiEncontrado.Mvc.ViewModels.Admin;

public sealed class ArticleEditViewModel
{
    public string? Id { get; set; }

    [Required, StringLength(120)]
    public string Title { get; set; } = string.Empty;

    [Required, RegularExpression(@"^[a-z0-9]+(?:-[a-z0-9]+)*$", ErrorMessage = "Use um slug em letras minúsculas, números e hífens.")]
    [StringLength(140)]
    public string Slug { get; set; } = string.Empty;

    [StringLength(500)]
    public string Summary { get; set; } = string.Empty;

    [StringLength(1200)]
    public string Intro { get; set; } = string.Empty;

    [Required]
    public string Body { get; set; } = string.Empty;

    [StringLength(80)]
    public string CollectionId { get; set; } = "conhecendo-jesus";

    [Range(1, 999)]
    public int CollectionOrder { get; set; } = 1;

    public string? ReferenceTextsCsv { get; set; }
    public string? CategoryIdsCsv { get; set; }
    public string? RelatedArticleIdsCsv { get; set; }
    public string? CoverImage { get; set; }
    public string? SeoTitle { get; set; }
    public string? SeoDescription { get; set; }
}
