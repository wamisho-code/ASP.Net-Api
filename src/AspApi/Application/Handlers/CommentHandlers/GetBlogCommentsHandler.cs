using AspApi.Application.Queries;
using AspApi.Dto;
using AspApi.Repositories;
using MediatR;

namespace AspApi.Application.Handlers.CommentHandlers;

public class GetBlogCommentsHandler:IRequestHandler<GetBlogCommentsQuery,List<CommentResponseDto>>
{
    private readonly ICommentRepository _commentRepository;
    public Task<List<CommentResponseDto>> Handle(GetBlogCommentsQuery request, CancellationToken cancellationToken)
    {
        return _commentRepository.GetBlogCommentAsync(request.BlogId, cancellationToken);
    }
}