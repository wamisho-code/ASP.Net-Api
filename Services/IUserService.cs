using AspApi.Dto;
using AspApi.Model;

namespace AspApi.Services;

public interface IUserService
{
    Task<string> AddUserAsync(RegisterDto dto);
    Task<User> GetUserByEmail(string email);
    Task<User> GetUserById(int id);

}