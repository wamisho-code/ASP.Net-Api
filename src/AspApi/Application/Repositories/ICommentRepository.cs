using AspApi.Dto;
using AspApi.Model;

namespace AspApi.Repositories;

public interface ICommentRepository
{
    Task<string> AddCommentAsync(Comment comment,CancellationToken cancellationToken);
    Task<bool> DeleteCommentAsync(int id,CancellationToken cancellationToken);
    Task<string> EditCommentAsync(Comment comment ,CancellationToken cancellationToken);
    Task<List<CommentResponseDto>> GetBlogCommentAsync(int blogId, CancellationToken cancellationToken);
}