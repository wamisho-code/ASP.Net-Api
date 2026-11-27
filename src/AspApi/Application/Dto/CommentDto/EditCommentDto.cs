using System.ComponentModel.DataAnnotations;

namespace AspApi.Dto;

public record EditCommentDto
{
    [Required(ErrorMessage = "Content is required")]
    [StringLength(600,MinimumLength = 1)]
    public string Content { get; set; }
    [Required(ErrorMessage = "user can't be verified")]
    public int CommentId { get; set; }
};