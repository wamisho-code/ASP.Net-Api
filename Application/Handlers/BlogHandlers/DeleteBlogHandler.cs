using AspApi.Application.Commands;
using AspApi.Repositories;
using MediatR;

namespace AspApi.Application.Handlers;

public class DeleteBlogHandler:IRequestHandler<DeleteBlogByIdCommand,bool>
{
    private readonly IBlogRepository _blogRepository;

    public DeleteBlogHandler(IBlogRepository blogRepository)
    {
        _blogRepository = blogRepository;
    }

    public Task<bool> Handle(DeleteBlogByIdCommand request, CancellationToken cancellationToken)
    {
        return _blogRepository.DeleteBlogAsync(request.blogId, cancellationToken);
    }
}