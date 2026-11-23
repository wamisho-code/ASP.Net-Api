using AspApi.Dto;
using AspApi.Exceptions;
using AspApi.Services;
using AspApi.utility;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace AspApi.Controllers;
[ApiController]
[Route("/api/auth")]
public class AuthController:ControllerBase
{
    private readonly ISender _sender;
    

    public AuthController(ISender sender)
    {
        _sender = sender;
    }
    [HttpPost("register")]
    public async Task<ActionResult<string>> RegisterUser(RegisterDto dto)
    {
        try
        {
            var command = ObjectMappings.ToRegisterCommad(dto);
            var result = await _sender.Send(command);
            return Ok(result);
        }
        catch (UserException ue)
        {
            return Conflict(new { message = ue.Message });
        }
        catch (Exception e)
        {
            return Problem(
                detail: "Something went wrong",
                statusCode: StatusCodes.Status500InternalServerError
            );
        }
        
    }

    [HttpPost("login")]
    public async Task<ActionResult<LoginResponseDto>> LoginUser(LoginRequestDto dto)
    {
        try
        {
            var command = ObjectMappings.ToLoginCommand(dto);
            var result = await _sender.Send(command);
            return Ok(result);
        }
        catch (UserException ue)
        {
            return NotFound(ue.Message);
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