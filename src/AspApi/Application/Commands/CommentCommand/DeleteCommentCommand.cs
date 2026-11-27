using AspApi.Dto;
using MediatR;

namespace AspApi.Application.Commands.CommentCommand;

public record DeleteCommentCommand(DeleteCommentDto Dto):IRequest<bool>;