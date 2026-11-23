using AspApi.Dto;
using AspApi.Model;

namespace AspApi.Services;

public interface ITokenService
{
    LoginResponseDto GenerateToken(User user);
}