using AspApi.Application.Commands;
using AspApi.Dto;
using AspApi.Repositories;
using AspApi.utility;
using MediatR;

namespace AspApi.Application.Handlers;

public class PostBlogHandler:IRequestHandler<PostBlogCommand,BlogCreatedDto>
{
    private readonly IBlogRepository _blogRepository;

    public PostBlogHandler(IBlogRepository blogRepository)
    {
        _blogRepository = blogRepository;
    }
    public async Task<BlogCreatedDto> Handle(PostBlogCommand request, CancellationToken cancellationToken)
    {
        var blog = ObjectMappings.ToBlog(request.Dto,request.userID);
        var result= await _blogRepository.AddBlogAsync(blog, cancellationToken);
        return ObjectMappings.ToBlogCreatedDto(result,"Blog Posted Successfully!");
    }
}