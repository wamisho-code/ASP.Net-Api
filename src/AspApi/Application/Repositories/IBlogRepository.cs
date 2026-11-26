using AspApi.Dto;
using AspApi.Model;

namespace AspApi.Repositories;

public interface IBlogRepository
{
    Task<Blog> AddBlogAsync(Blog blog,CancellationToken cancellationToken);
    Task<Blog> GetBlogAsync(int id,CancellationToken cancellationToken);
    Task<List<Blog>> GetUserBlogsAsync(int userId,CancellationToken cancellationToken);
    Task<List<Blog>> GetBlogsAsync(CancellationToken cancellationToken);
    Task<bool> DeleteBlogAsync(int id,CancellationToken cancellationToken);
    Task<Blog> UpdateBlogAsync(BlogUpdateDto dto,CancellationToken cancellationToken);
}