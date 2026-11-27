using AspApi.Application.Commands.CommentCommand;
using AspApi.Dto;
using AspApi.Repositories;
using AspApi.utility;
using MediatR;

namespace AspApi.Application.Handlers.CommentHandlers;

public class AddCommentHandler:IRequestHandler<AddCommentCommand,string>
{
    private readonly ICommentRepository _commentRepository;
    private readonly ICommentNotifier _commentNotifier;

    public AddCommentHandler(ICommentRepository commentRepository,
        ICommentNotifier commentNotifier)
    {
        _commentRepository = commentRepository;
        _commentNotifier = commentNotifier;
    }

    public async Task<string> Handle(AddCommentCommand request, CancellationToken cancellationToken)
    {
        var comment = CommentObjectMappings.ToComment(request.Dto, request.UserId);
        var result= await _commentRepository.AddCommentAsync(comment, cancellationToken);
        var commentResponse = CommentObjectMappings.ToCommentResponseDto(comment);
        await _commentNotifier.BroadcastCommentAddedAsync(comment.BlogId, commentResponse, cancellationToken);
        return result;
    }
}