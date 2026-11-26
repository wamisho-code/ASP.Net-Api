using AspApi.Application.Handlers;
using AspApi.Application.Queries;
using AspApi.Model;
using AspApi.Repositories;
using NSubstitute;

namespace AspApi.Tests.Handlers;

public class GetAllBlogsTest
{
    private readonly IBlogRepository _blogRepository= Substitute.For<IBlogRepository>();
    private readonly GetAllBlogsHandler _handler;

    public GetAllBlogsTest()
    {
        _handler = new GetAllBlogsHandler(_blogRepository);
    }

    
    public static GetAllBlogsQuery Query() =>
        new GetAllBlogsQuery();

    [Fact]
    public async Task Handle_ValidQuery_CallsRepo()
    {
        var query = Query();
        await _handler.Handle(query,CancellationToken.None);
        await _blogRepository
            .Received(1)
            .GetBlogsAsync(Arg.Any<CancellationToken>());

    }

    [Fact]
    public async Task Handle_ValidCommand_ReturnsList()
    {
        var query = Query();
        _blogRepository.GetBlogsAsync(Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(new List<Blog>()));
        var result = await _handler.Handle(query, CancellationToken.None);
        Assert.Empty(result);
    }
    
}