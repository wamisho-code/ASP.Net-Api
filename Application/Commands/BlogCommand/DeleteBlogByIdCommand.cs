using MediatR;

namespace AspApi.Application.Commands;

public record DeleteBlogByIdCommand(int blogId):IRequest<bool>;