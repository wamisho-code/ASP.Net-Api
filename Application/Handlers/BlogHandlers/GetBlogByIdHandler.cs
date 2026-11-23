using AspApi.Application.Queries;
using AspApi.Model;
using AspApi.Repositories;
using MediatR;

namespace AspApi.Application.Handlers;

public class GetBlogByIdHandler:IRequestHandler<GetBlogByIdQuery,Blog>
{
    private readonly IBlogRepository _blogRepository;

    public GetBlogByIdHandler(IBlogRepository blogRepository)
    {
        _blogRepository = blogRepository;
    }
    public Task<Blog> Handle(GetBlogByIdQuery request, CancellationToken cancellationToken)
    {
        return _blogRepository.GetBlogAsync(request.blogId, cancellationToken);
    }
}