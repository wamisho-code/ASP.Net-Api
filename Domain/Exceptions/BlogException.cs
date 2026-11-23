namespace AspApi.Exceptions;

public class BlogException:Exception
{
    public int StatusCode { get; set; }
    public BlogException(string message,int statusCode) : base(message)
    {
        StatusCode = statusCode;
    }

    public static BlogException NotFound(int blogId) =>
        new BlogException($"Blog with id {blogId} not Found.", StatusCodes.Status404NotFound);
    public static BlogException Forbidden() =>
        new BlogException($"You are not allowed to modify or delete this blog.", StatusCodes.Status403Forbidden);
    public static BlogException BadRequest(string message) =>
        new(message,StatusCodes.Status400BadRequest);
}