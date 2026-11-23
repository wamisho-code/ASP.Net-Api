using AspApi.Dto;
using MediatR;

namespace AspApi.Application.Commands;

public record UpdateBlogCommand(BlogUpdateDto dto):IRequest<BlogCreatedDto>;