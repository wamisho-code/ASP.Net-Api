using AspApi.Dto;
using AspApi.Model;
using MediatR;

namespace AspApi.Application.Queries;

public record GetBlogCommentsQuery(int BlogId):IRequest<List<CommentResponseDto>>;