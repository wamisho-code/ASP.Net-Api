using AspApi.Application.Handlers;
using AspApi.Application.Queries;
using AspApi.Model;
using AspApi.Repositories;
using NSubstitute;

namespace AspApi.Tests.Handlers;

public class GetUserBlogByIdHandlerTest
{
    private readonly IBlogRepository _blogRepository= Substitute.For<IBlogRepository>();
    private readonly GetBlogByIdHandler _handler;

    public GetUserBlogByIdHandlerTest()
    {
        _handler =new  GetBlogByIdHandler(_blogRepository);
        _blogRepository.GetBlogAsync(5, Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(new Blog
            {
                Title = "This is my blog",
                Content = "The Detail"
            }));
    }

    private static GetBlogByIdQuery Query(int id) =>
        new GetBlogByIdQuery(id);

    [Fact]
    public async Task Handle_ValidGetBlogById()
    {
        var query = Query(5);
        var result = await _handler.Handle(query,CancellationToken.None);
        Assert.Equal(result.Title,"This is my blog");
        Assert.Equal(result.Content,"The Detail");
    }

    [Fact]
    public async Task Handle_InvalidId()
    {
        var query = Query(6);
        var result = await _handler.Handle(query, CancellationToken.None);
        Assert.Null(result);
    }

}