using AspApi.Application.Commands.CommentCommand;
using AspApi.Application.Queries;
using AspApi.Dto;
using AspApi.Model;

namespace AspApi.utility;

public class CommentObjectMappings
{
    public static Comment ToComment(AddCommentDto dto,int userId)
    {
        return new Comment
        {
            Content = dto?.Content,
            UserId = userId,
            BlogId = dto.BlogId,
        };
    }

    public static Comment ToEditedComment(EditCommentDto dto, int userId)
    {
        return new Comment
        {
            UserId = userId,
            Id = dto.CommentId,
            Content = dto.Content
        };
    }

    public static AddCommentCommand ToAddCommentCommand(AddCommentDto dto, int userId)
    {
        return new AddCommentCommand(
            Dto :dto,
            UserId : userId
        );
    }

    public static GetBlogCommentsQuery ToGetBlogCommentsQuery(int id)
    {
        return new GetBlogCommentsQuery(id);
    }

    public static CommentResponseDto ToCommentResponseDto(Comment comment)
    {
        return new CommentResponseDto
        {
            Content = comment.Content,
            Id = comment.Id,
            FullName = comment.User.FullName,
            CreatedAt = comment.CreatedAt
        };
    }
}