using AspApi.Dto;
using MediatR;

namespace AspApi.Application.Commands.CommentCommand;

public record AddCommentCommand(AddCommentDto Dto,int UserId):IRequest<string>;
