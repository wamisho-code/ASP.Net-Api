using AspApi.Application.Handlers;
using AspApi.Application.Queries;
using AspApi.Model;
using AspApi.Repositories;
using NSubstitute;

namespace AspApi.Tests.Handlers;

public class GetUserBlogsHandlerTest
{
    private readonly IBlogRepository _blogRepository= Substitute.For<IBlogRepository>();
    private readonly GetUserBlogsHandler _handler;

    public GetUserBlogsHandlerTest()
    {
        _handler = new GetUserBlogsHandler(_blogRepository);
        _blogRepository.GetUserBlogsAsync(5, Arg.Any<CancellationToken>())
            .Returns(new List<Blog>
            {
                new Blog
                {
                    Title = "abc",
                }
            });
    }

    private static GetUserBlogsQuery Query(int id) =>
        new GetUserBlogsQuery(id);

    [Fact]
    public async Task Handle_ValidGetUserBlogs()
    {
        var query = Query(5);
        var result = await _handler.Handle(query,CancellationToken.None);
        var blog = Assert.Single(result);
        Assert.Equal(blog.Title,"abc");
        
    }

    [Fact]
    public async Task Handle_InvalidGetUserBlogs()
    {
        var query = Query(6);
        var result = await _handler.Handle(query,CancellationToken.None);
        Assert.Null(result);
    }
    
}