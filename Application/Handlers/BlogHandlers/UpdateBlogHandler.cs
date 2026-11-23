using AspApi.Application.Commands;
using AspApi.Dto;
using AspApi.Repositories;
using AspApi.utility;
using MediatR;

namespace AspApi.Application.Handlers;

public class UpdateBlogHandler:IRequestHandler<UpdateBlogCommand,BlogCreatedDto>
{
    private readonly IBlogRepository _blogRepository;

    public UpdateBlogHandler(IBlogRepository blogRepository)
    {
        _blogRepository = blogRepository;
    }
    public async Task<BlogCreatedDto> Handle(UpdateBlogCommand request, CancellationToken cancellationToken)
    {
       var result = await _blogRepository.UpdateBlogAsync(request.dto,cancellationToken);
       return ObjectMappings.ToBlogCreatedDto(result, "Blog updated successfully!");
    }
}