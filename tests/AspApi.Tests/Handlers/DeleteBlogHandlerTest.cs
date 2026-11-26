using AspApi.Application.Commands;
using AspApi.Application.Handlers;
using AspApi.Repositories;
using NSubstitute;

namespace AspApi.Tests.Handlers;

public class DeleteBlogHandlerTest
{
    private readonly IBlogRepository _blogRepository = Substitute.For<IBlogRepository>();
    private readonly DeleteBlogHandler _handler;
    public DeleteBlogHandlerTest()
    {
        _handler = new DeleteBlogHandler(_blogRepository);
        _blogRepository
            .DeleteBlogAsync(5, Arg
                .Any<CancellationToken>())
            .Returns(Task.FromResult(true));
    }

    private static DeleteBlogByIdCommand Command(int id) =>
        new DeleteBlogByIdCommand(id);

    [Fact]
    public async Task Handle_ValidID_DeleteBlog()
    {
        var command = Command(5);
        var result =await _handler.Handle(command,CancellationToken.None);
        Assert.True(result);
    }

    [Fact]
    public async Task Handle_InValidId_DeleteBlog()
    {
        var command = Command(4);
        var result = await _handler.Handle(command, CancellationToken.None);
        Assert.False(result);
    }
}