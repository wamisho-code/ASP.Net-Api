using System.ComponentModel.DataAnnotations;

namespace AspApi.Dto;

public record AddCommentDto
{
    [Required(ErrorMessage = "Content is required")]
    [StringLength(600,MinimumLength = 1)]
    public string Content { get; set; }
    [Required(ErrorMessage = "Blog can't be verified")]
    public int BlogId { get; set; }
};