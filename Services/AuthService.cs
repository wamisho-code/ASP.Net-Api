using AspApi.Dto;
using AspApi.Exceptions;

namespace AspApi.Services;

public class AuthService:IAuthService
{
    private readonly ITokenService _tokenService;
    private readonly IUserService _userService;

    public AuthService(ITokenService tokenService, IUserService userService)
    {
        _tokenService = tokenService;
        _userService = userService;
    }

    public async Task<LoginResponseDto> LoginAsync(LoginRequestDto dto)
    {
        var email = dto.Email.Trim().ToLower();
        var user = await _userService.GetUserByEmail(email);
        if (user == null)
        {
            throw new UserException("User Not Found");
        }
        return _tokenService.GenerateToken(user);
        
    }
}