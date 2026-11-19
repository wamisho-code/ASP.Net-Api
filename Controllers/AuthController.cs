using AspApi.Dto;
using AspApi.Exceptions;
using AspApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace AspApi.Controllers;
[ApiController]
[Route("/api/auth")]
public class AuthController:ControllerBase
{
    private readonly IUserService _userService;
    private readonly IAuthService _authService;

    public AuthController(IUserService service,IAuthService authService)
    {
        _userService = service;
        _authService = authService;
    }
    [HttpPost("register")]
    public async Task<ActionResult<string>> RegisterUser(RegisterDto dto)
    {
        try
        {
            var result = await _userService.AddUserAsync(dto);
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
            var result = await _authService.LoginAsync(dto);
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