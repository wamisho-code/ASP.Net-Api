using AspApi.Dto;
using MediatR;

namespace AspApi.Application.Commands;

public record PostBlogCommand(PostBlogDto Dto,int userID ):IRequest<BlogCreatedDto>;