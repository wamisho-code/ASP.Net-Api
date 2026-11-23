using System.ComponentModel.DataAnnotations;

namespace AspApi.Dto;

public record PostBlogDto
{
    [Required(ErrorMessage = "Title in required")]
    [StringLength(100,MinimumLength = 3)]
    public string Title { get; set; } = string.Empty;
    [Required(ErrorMessage = "Title in required")]
    [StringLength(100000,MinimumLength = 3)]
    public string Content { get; set; } = string.Empty;
    [Required(ErrorMessage = "Title in required")]
    [StringLength(500,MinimumLength = 3)]
    public string ImageUrl { get; set; } = string.Empty;
}