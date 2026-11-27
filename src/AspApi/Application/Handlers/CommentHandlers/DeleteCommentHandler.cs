using AspApi.Application.Commands.CommentCommand;
using AspApi.Repositories;
using MediatR;

namespace AspApi.Application.Handlers.CommentHandlers;

public class DeleteCommentHandler:IRequestHandler<DeleteCommentCommand,bool>
{
    private readonly ICommentRepository _commentRepository;

    public DeleteCommentHandler(ICommentRepository commentRepository)
    {
        _commentRepository = commentRepository;
    }

    public async Task<bool> Handle(DeleteCommentCommand request, CancellationToken cancellationToken)
    {
       return await _commentRepository.DeleteCommentAsync(request.Dto.CommentID, cancellationToken);
    }
}