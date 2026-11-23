using AspApi.Application.Queries;
using AspApi.Model;
using AspApi.Repositories;
using MediatR;

namespace AspApi.Application.Handlers;

public class GetAllBlogsHandler:IRequestHandler<GetAllBlogsQuery,List<Blog>>
{
    private readonly IBlogRepository _blogRepository;

    public GetAllBlogsHandler(IBlogRepository blogRepository)
    {
        _blogRepository = blogRepository;
    }
    public Task<List<Blog>> Handle(GetAllBlogsQuery request, CancellationToken cancellationToken)
    {
        return _blogRepository.GetBlogsAsync(cancellationToken);
    }
}