using AspApi.Application.Queries;
using AspApi.Model;
using AspApi.Repositories;
using MediatR;

namespace AspApi.Application.Handlers;

public class GetUserBlogsHandler:IRequestHandler<GetUserBlogsQuery,List<Blog>>
{
    private readonly IBlogRepository _blogRepository;

    public GetUserBlogsHandler(IBlogRepository blogRepository)
    {
        _blogRepository = blogRepository;
    }
    public Task<List<Blog>> Handle(GetUserBlogsQuery request, CancellationToken cancellationToken)
    {
        return _blogRepository.GetUserBlogsAsync(request.userId, cancellationToken);
    }
}