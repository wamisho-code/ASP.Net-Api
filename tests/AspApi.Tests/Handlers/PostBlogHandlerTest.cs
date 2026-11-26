using AspApi.Application.Commands;
using AspApi.Application.Handlers;
using AspApi.Dto;
using AspApi.Model;
using AspApi.Repositories;
using NSubstitute;
using NSubstitute.Core.DependencyInjection;

namespace AspApi.Tests.Handlers;

public class PostBlogHandlerTest
{
    private readonly IBlogRepository _blogRepository = Substitute.For<IBlogRepository>();
    private readonly PostBlogHandler _handler;

    public PostBlogHandlerTest()
    {
        _handler = new PostBlogHandler(_blogRepository);
        _blogRepository
            .AddBlogAsync(Arg.Any<Blog>(), Arg.Any<CancellationToken>())
            .Returns(callInfo => Task.FromResult(callInfo.Arg<Blog>()));
    }

    private static PostBlogCommand CreateCommand() =>
        new PostBlogCommand(
            new PostBlogDto
            {
                Title = "My First Blog",
                Content = "This is the content of my firs blog.",
                ImageUrl = "https://example.com/myimage.jpg"
            }, 1);

    [Fact]
    public async Task Handle_ValidCommand_SaveBlogOnce()
    {
        var command = CreateCommand();
        await _handler.Handle(command, CancellationToken.None);
        await _blogRepository.Received(1)
            .AddBlogAsync(
                Arg.Is<Blog>(b => b.Title == "My First Blog" && b.UserId == 1),
                Arg.Any<CancellationToken>()
            );
    }

    [Fact]
    public async Task Handle_ValidCommand_ReturnSuccessMessageAndTitle()
    {
        var command = CreateCommand();
        var result = await _handler.Handle(command,CancellationToken.None);
        Assert.Equal("Blog Posted Successfully!", result.Message);
        Assert.Equal("My First Blog",result.Title);
    }
    
}