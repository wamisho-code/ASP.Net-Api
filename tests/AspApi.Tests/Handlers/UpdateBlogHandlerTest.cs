using AspApi.Application.Commands;
using AspApi.Application.Handlers;
using AspApi.Dto;
using AspApi.Model;
using AspApi.Repositories;
using NSubstitute;

namespace AspApi.Tests.Handlers;

public class UpdateBlogHandlerTest
{
    private readonly IBlogRepository _blogRepository= Substitute.For<IBlogRepository>();
    private readonly UpdateBlogHandler _handler;

    public UpdateBlogHandlerTest()
    {
        _handler = new UpdateBlogHandler(_blogRepository);
    }

    private static UpdateBlogCommand Command()
        => new UpdateBlogCommand(
            new BlogUpdateDto
            {
                UserId = 1,
                Title = "Abebe",
                Id = 2,
                Content = "Abebe beso bela",
                ImageUrl = "https://abebe.com/image.png"
            }
        );

    [Fact]
    public async Task Handle_ValidCommand_SendsDtoToRepository()
    {
        // Arrange
        var command = Command();
        _blogRepository.UpdateBlogAsync(Arg.Any<BlogUpdateDto>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(new Blog { Id = 2, Title = "Abebe" }));

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        await _blogRepository.Received(1).UpdateBlogAsync(
            Arg.Is<BlogUpdateDto>(bu => bu.Id == 2 && bu.Title == "Abebe" && bu.UserId == 1),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_ValidUpdateBlog_ReturnDto()
    {
        var command = Command();
        _blogRepository.UpdateBlogAsync(Arg.Any<BlogUpdateDto>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(new Blog
            {
                Title = "Abebe",
                Id = 2,
                UserId = 1,
            }));
        var result = await _handler.Handle(command, CancellationToken.None);
        Assert.Equal(result.Title,"Abebe");
    }
}