using AspApi.Application.Commands;
using AspApi.Application.Queries;
using AspApi.Dto;
using AspApi.Model;

namespace AspApi.utility;

public class ObjectMappings
{
    public static User ToUser( RegisterDto dto)
    {
        
        return new User
        {
            FullName = dto.FullName.Trim(),
            Email = dto.Email.Trim().ToLowerInvariant(),
            Phone = dto.Phone.Trim(),
        };
    }

    public static Blog ToBlog(PostBlogDto dto,int userID)
    {
        return new Blog
        {
            Title = dto.Title,
            Content = dto.Content,
            ImageUrl = dto.ImageUrl,
            UserId = userID,
        };
    }

    public static BlogCreatedDto ToBlogCreatedDto(Blog blog,string message)
    {
        return new BlogCreatedDto
        {
            Title = blog.Title,
            Message = message
        };
    }

    public static RegisterUserCommand ToRegisterCommad(RegisterDto dto)
    {
        return new  RegisterUserCommand(dto);
    }
    public static PostBlogCommand ToPostBlogCommad(PostBlogDto dto,int userID)
    {
        return new  PostBlogCommand(dto,userID);
    }
    public static UpdateBlogCommand ToUpdateBlogCommand(BlogUpdateDto dto)
    {
        return new  UpdateBlogCommand(dto);
    }

    public static LoginUserCommand ToLoginCommand(LoginRequestDto dto)
    {
        return new LoginUserCommand(dto);
    }

    public static GetBlogByIdQuery ToGetBlogByIdQuery(int id)
    {
        return new GetBlogByIdQuery(id);
    }

    public static PostBlogCommand ToPostBlogCommand(PostBlogDto dto,int userId)
    {
        return new PostBlogCommand(dto, userId);
    }

    public static DeleteBlogByIdCommand ToDeleteBlogByIdCommand(int id)
    {
        return new DeleteBlogByIdCommand(id);
    }

    public static GetUserBlogsQuery ToUserBlogsQuery(int id)
    {
        return new GetUserBlogsQuery(id);
    }
    
}