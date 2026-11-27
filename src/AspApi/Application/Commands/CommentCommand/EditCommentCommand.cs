using AspApi.Dto;
using MediatR;

namespace AspApi.Application.Commands.CommentCommand;

public record EditCommentCommand(EditCommentDto Dto,int UserId):IRequest<string>;