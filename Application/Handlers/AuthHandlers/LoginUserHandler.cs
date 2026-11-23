using AspApi.Application.Commands;
using AspApi.Dto;
using AspApi.Repositories;
using AspApi.Services;
using MediatR;

namespace AspApi.Application.Handlers;

public class LoginUserHandler:IRequestHandler<LoginUserCommand,LoginResponseDto>
{
    private readonly ITokenService _tokenService;
    private readonly IUserRepository _userRepository;

    public LoginUserHandler(ITokenService tokenService,IUserRepository userRepository)
    {
        _tokenService = tokenService;
        _userRepository = userRepository;
    }
    public async Task<LoginResponseDto> Handle(LoginUserCommand request, CancellationToken cancellationToken)
    {
        var email = request.dto.Email.Trim().ToLower();
        var user = await _userRepository.GetUserByEmailAsync(email);
        var result = _tokenService.GenerateToken(user);
        return result;
    }
}