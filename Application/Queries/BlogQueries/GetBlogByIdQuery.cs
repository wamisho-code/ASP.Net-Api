using AspApi.Model;
using MediatR;

namespace AspApi.Application.Queries;

public record GetBlogByIdQuery(int blogId):IRequest<Blog>;