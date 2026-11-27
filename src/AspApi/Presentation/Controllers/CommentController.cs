using System.Security.Claims;
using AspApi.Dto;
using AspApi.utility;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AspApi.Controllers;
[ApiController]
[Route("api/comments")]
[Authorize]
public class CommentController:ControllerBase
{
    private readonly ISender _sender;

    public CommentController(ISender sender)
    {
        _sender = sender;
    }
    [HttpPost("add-comment")]
    public async Task<ActionResult<string>> AddComment(AddCommentDto dto)
    {
        try
        {
            var userId = int.Parse(HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var command = CommentObjectMappings.ToAddCommentCommand(dto, userId);
            var result = await _sender.Send(command);
            return StatusCode(StatusCodes.Status201Created,result);
        }
        catch (Exception e)
        {
            return StatusCode(StatusCodes.Status409Conflict,e.Message);
        }
    }
    [AllowAnonymous]
    [HttpGet("blog/{id}")]
    public async Task<ActionResult<List<CommentResponseDto>>> GetBlogComments(int id)
    {
        try
        {
            var query = CommentObjectMappings.ToGetBlogCommentsQuery(id);
            var result = await _sender.Send(query);
            return StatusCode(StatusCodes.Status200OK, result);
        }
        catch (Exception e)
        {
            return StatusCode(StatusCodes.Status409Conflict, e.Message);
        }
    }
     
}