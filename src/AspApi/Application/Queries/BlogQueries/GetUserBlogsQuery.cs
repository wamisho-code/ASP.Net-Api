using AspApi.Model;
using MediatR;

namespace AspApi.Application.Queries;

public record GetUserBlogsQuery(int userId) : IRequest<List<Blog>>;
