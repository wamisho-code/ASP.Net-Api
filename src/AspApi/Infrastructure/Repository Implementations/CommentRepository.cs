using AspApi.Data;
using AspApi.Dto;
using AspApi.Model;
using Microsoft.EntityFrameworkCore;

namespace AspApi.Repositories;

public class CommentRepository:ICommentRepository
{
    private readonly AppDbContext _context;

    public CommentRepository(AppDbContext context)
    {
        _context = context;
    }
    public async Task<string> AddCommentAsync(Comment comment,CancellationToken cancellationToken)
    {
        _context.Comments.AddAsync(comment);
        await _context.SaveChangesAsync(cancellationToken);
        return comment.Content;
    }

    public async Task<bool> DeleteCommentAsync(int id,CancellationToken cancellationToken)
    {
        var comment = await _context.Comments.Where(c => c.Id == id)
            .ExecuteDeleteAsync(cancellationToken);
        return comment > 0;
    }

    public async Task<string> EditCommentAsync(Comment newComment,CancellationToken cancellationToken)
    {
        var oldComment = await _context.Comments
            .Where(c => c.Id == newComment.Id && c.UserId==newComment.Id)
            .FirstOrDefaultAsync(cancellationToken);
        if (!string.IsNullOrWhiteSpace(newComment.Content))
            oldComment.Content = newComment.Content;
        await _context.SaveChangesAsync(cancellationToken);
        return newComment.Content;
    }

    public async Task<List<CommentResponseDto>> GetBlogCommentAsync(int blogId, CancellationToken cancellationToken)
    {
        var comments = await _context.Comments
            .Where(c => c.BlogId == blogId)
            .OrderByDescending(c=>c.CreatedAt)
            .Select(c => new CommentResponseDto
            {
                Content = c.Content,
                Id = c.Id,
                FullName = c.User.FullName,
                CreatedAt = c.CreatedAt,
            }).ToListAsync(cancellationToken);
        return comments;
    }
}