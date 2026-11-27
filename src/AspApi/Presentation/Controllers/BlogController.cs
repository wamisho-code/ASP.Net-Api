using System.Security.Claims;
using AspApi.Application.Queries;
using AspApi.Dto;
using AspApi.Exceptions;
using AspApi.Model;
using AspApi.Services;
using AspApi.utility;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AspApi.Controllers;
[ApiController]
[Route("/api/blog")]
[Authorize]
public class BlogController:ControllerBase
{
    private readonly ISender _sender;

    public BlogController(ISender sender)
    {
        _sender = sender;
    }
    [AllowAnonymous]
    [HttpGet("all")]
    public async Task<ActionResult<List<Blog>>> GetBlogs()
    {
        try
        {
            var query =new  GetAllBlogsQuery();
            var result = await _sender.Send(query);
            return Ok(result);
        }
        catch (BlogException be)
        {
            return Problem(
                detail: be.Message,
                statusCode: be.StatusCode
            );
        }
        catch (Exception e)
        {
            return Problem(
                detail: "Something went wrong",
                statusCode: StatusCodes.Status500InternalServerError
            );
        }
    }
    [AllowAnonymous]
    [HttpGet("{id}")]
    public async Task<ActionResult<Blog>> GetBlog(int id)
    {
        try
        {
            var query = ObjectMappings.ToGetBlogByIdQuery(id);
            var result = await _sender.Send(query);
            return Ok(result);
        }
        catch (Exception e)
        {
            return Problem(
                detail: "Something went wrong",
                statusCode: StatusCodes.Status500InternalServerError
            );
        }
    }

    [HttpPost("post")]
    public async Task<ActionResult<BlogCreatedDto>> PostBlog(PostBlogDto dto)
    {
        try
        {
            var userId = int.Parse(HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var query = ObjectMappings.ToPostBlogCommad(dto, userId);
            var result = await _sender.Send(query);
            return Ok(result);
        }catch (BlogException be)
        {
            return Problem(
                detail: be.Message,
                statusCode: be.StatusCode
            );
        }
        catch (Exception e)
        {
            return Problem(
                detail: "Something went wrong",
                statusCode: StatusCodes.Status500InternalServerError
            );
        }
    }

    [HttpDelete("delete/{id}")]
    public async Task<ActionResult<bool>> DeleteBlog(int id)
    {
        try
        {
            var command = ObjectMappings.ToDeleteBlogByIdCommand(id);
            var result = await _sender.Send(command);
            return Ok(result);
        }
        catch (Exception e)
        {
            return Problem(
                detail: "Something went wrong",
                statusCode: StatusCodes.Status500InternalServerError
            );
        }
    }

    [HttpPut("update")]
    public async Task<ActionResult<BlogCreatedDto>> UpdateBlog(BlogUpdateDto dto)
    {
        try
        {
            var command = ObjectMappings.ToUpdateBlogCommand(dto);
            var result = _sender.Send(command);
            return Ok(result);
        }catch (BlogException be)
        {
            return Problem(
                detail: be.Message,
                statusCode: be.StatusCode
            );
        }
        catch (Exception e)
        {
            return Problem(
                detail: "Something went wrong",
                statusCode: StatusCodes.Status500InternalServerError
            );
        }
    }

    [HttpGet("my-blogs/{userId}")]
    public async Task<ActionResult<List<Blog>>> GetUserBlogs(int userId)
    {
        try
        {
            var query = ObjectMappings.ToUserBlogsQuery(userId);
            var result = await _sender.Send(query);
            return result;
        }catch (BlogException be)
        {
            return Problem(
                detail: be.Message,
                statusCode: be.StatusCode
            );
        }
        catch (Exception e)
        {
            return Problem(
                detail: "Something went wrong",
                statusCode: StatusCodes.Status500InternalServerError
            );
        }
        
    }
    
    
    
}