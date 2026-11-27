using System.ComponentModel.DataAnnotations;

namespace AspApi.Dto;

public record DeleteCommentDto
{
    [Range(1,int.MaxValue,ErrorMessage = "Invalid comment id")]
    public int CommentID { get; set; }
};