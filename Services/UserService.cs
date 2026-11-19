using AspApi.Dto;
using AspApi.Exceptions;
using AspApi.Model;
using AspApi.Repositories;
using AspApi.utility;
using Microsoft.AspNetCore.Identity;

namespace AspApi.Services;

public class UserService:IUserService
{
    private readonly IUserRepository _repo;
    private readonly IPasswordHasher<User> _passwordHasher;
    
    public UserService(IUserRepository repo,
        IPasswordHasher<User> passwordHasher,
        ITokenService tokenService)
    {
        _repo = repo;
        _passwordHasher = passwordHasher;
    }

    public async Task<string> AddUserAsync(RegisterDto dto)
    {
        var emailExists = await _repo.CheckUserByEmailAsync(dto.Email);
        if(emailExists)
            throw new UserException("Email already taken");

        var user = ObjectMappings.ToUser(dto);
        user.PasswordHash = _passwordHasher.HashPassword(user, dto.Password);
        return await _repo.AddUserAsync(user);
    }

    public Task<bool> CheckUserByEmailAsync(string email)
    {
        return _repo.CheckUserByEmailAsync(email);
    }

    public Task<User> GetUserById(int id)
    {
        return _repo.GetUserById(id);
    }
    public Task<User> GetUserByEmail(string email)
    {
        return _repo.GetUserByEmailAsync(email);
    }
    

    
}