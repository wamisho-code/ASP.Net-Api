using AspApi.Model;
using MediatR;

namespace AspApi.Application.Queries;

public record GetAllBlogsQuery():IRequest<List<Blog>>;