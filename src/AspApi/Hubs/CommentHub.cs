using Microsoft.AspNetCore.SignalR;

namespace AspApi.Hubs;

public class CommentHub:Hub
{
    public async Task JoinBlogGroup(int blogId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, $"blog-{blogId}");
    }

    public async Task LeaveBlogGroup(int blogId)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"blog-{blogId}");
    }
}