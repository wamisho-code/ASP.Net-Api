using AspApi.Dto;

namespace AspApi.Repositories;

public interface ICommentNotifier
{
    Task BroadcastCommentAddedAsync(int blogId, CommentResponseDto dto, CancellationToken cancellationToken);
    
}