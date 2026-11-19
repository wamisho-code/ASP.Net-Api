using AspApi.Model;

namespace AspApi.Repositories;

public interface IUserRepository
{
    Task<string> AddUserAsync(User user);
    Task<bool> CheckUserByEmailAsync(string email);
    Task<User> GetUserByEmailAsync(string email);

    Task<User?> GetUserById(int id);
}