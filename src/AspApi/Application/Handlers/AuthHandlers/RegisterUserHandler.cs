using AspApi.Application.Commands;
using AspApi.Exceptions;
using AspApi.Model;
using AspApi.Repositories;
using AspApi.utility;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace AspApi.Application.Handlers;

public class RegisterUserHandler:IRequestHandler<RegisterUserCommand,string>
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher<User> _passwordHasher;

    public RegisterUserHandler(IUserRepository userRepository,IPasswordHasher<User> passwordHasher)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
    }
    public async Task<string> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var doesEmailExist=await _userRepository.CheckUserByEmailAsync(request.Dto.Email);
            if (doesEmailExist)
                throw new UserException("Email Already exists.");
            var user = ObjectMappings.ToUser(request.Dto);
            user.PasswordHash = _passwordHasher.HashPassword(user,request.Dto.Password);
            return await _userRepository.AddUserAsync(user, cancellationToken);
        }
        catch (UserException ue)
        {
            throw ue;
        }
       
    }
}