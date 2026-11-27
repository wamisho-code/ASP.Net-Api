using AspApi.Application.Commands.CommentCommand;
using AspApi.Dto;
using AspApi.Repositories;
using AspApi.utility;
using MediatR;

namespace AspApi.Application.Handlers.CommentHandlers;

public class EditCommentHandler:IRequestHandler<EditCommentCommand,string>
{
    private readonly ICommentRepository _commentRepository;

    public EditCommentHandler(ICommentRepository commentRepository)
    {
        _commentRepository = commentRepository;
    }

    public async Task<string> Handle(EditCommentCommand request, CancellationToken cancellationToken)
    {
        var newComment = CommentObjectMappings.ToEditedComment(request.Dto,request.UserId);
        return await _commentRepository.EditCommentAsync(newComment,cancellationToken);
    }
}