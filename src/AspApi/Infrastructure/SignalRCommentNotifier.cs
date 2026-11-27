using AspApi.Dto;
using AspApi.Hubs;
using AspApi.Repositories;
using Microsoft.AspNetCore.SignalR;

namespace AspApi.Infrastructure;

public class SignalRCommentNotifier:ICommentNotifier
{
    private readonly IHubContext<CommentHub> _hubContext;

    public SignalRCommentNotifier(IHubContext<CommentHub> hubContext)
    {
        _hubContext = hubContext;
    }

    public async Task BroadcastCommentAddedAsync(int blogId, CommentResponseDto dto, CancellationToken cancellationToken)
    {
        await _hubContext.Clients
            .Group($"blog-{blogId}")
            .SendAsync("ReceiveNewComment", dto, cancellationToken);
    }
}