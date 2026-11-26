using AspApi.Data;
using AspApi.Dto;
using AspApi.Exceptions;
using AspApi.Model;
using Microsoft.EntityFrameworkCore;

namespace AspApi.Repositories;

public class BlogRepository:IBlogRepository
{
    private readonly AppDbContext _context;
    public BlogRepository(AppDbContext context)
    {
        _context = context;
    }
    public async Task<Blog> AddBlogAsync(Blog blog,CancellationToken cancellationToken)
    {
        await  _context.BLogs.AddAsync(blog);
        await _context.SaveChangesAsync(cancellationToken);
        return blog;
    }

    public async Task<Blog> GetBlogAsync(int id,CancellationToken cancellationToken)
    {
        return  await _context.BLogs
            .Include(b=>b.User)
            .FirstOrDefaultAsync(b => b.Id == id,cancellationToken);
    }

    public async Task<List<Blog>> GetUserBlogsAsync(int userId,CancellationToken cancellationToken)
    {
        return await _context.BLogs
            .AsNoTracking()
            .Include(b => b.User)
            .Where(b => b.UserId == userId)
            .ToListAsync(cancellationToken);
    }
    

    public Task<List<Blog>> GetBlogsAsync(CancellationToken cancellationToken)
    {
        return _context.BLogs
            .Include(b=>b.User)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> DeleteBlogAsync(int id,CancellationToken cancellationToken)
    {
        var deleteBlog = await _context.BLogs
            .Where(b => b.Id == id)
            .ExecuteDeleteAsync(cancellationToken);
        return deleteBlog > 0;
    }

    public async Task<Blog> UpdateBlogAsync(BlogUpdateDto dto,CancellationToken cancellationToken)
    {
        var oldBlog = await _context.BLogs
            .FindAsync(dto.Id);
        if (oldBlog.UserId != dto.UserId)
            throw BlogException.Forbidden();
        if (oldBlog == null)
            throw BlogException.NotFound(dto.Id);
        if (!string.IsNullOrWhiteSpace(dto.Title))
            oldBlog.Title = dto.Title;
        if (!string.IsNullOrWhiteSpace(dto.Content))
            oldBlog.Content = dto.Content;
        if (!string.IsNullOrWhiteSpace(dto.ImageUrl))
            oldBlog.ImageUrl = dto.ImageUrl;
        oldBlog.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync(cancellationToken);
        return oldBlog;
    }
}