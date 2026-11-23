using AspApi.Application.Commands;
using AspApi.Repositories;
using AspApi.utility;
using MediatR;

namespace AspApi.Application.Handlers;

public class RegisterUserHandler:IRequestHandler<RegisterUserCommand,string>
{
    private readonly IUserRepository _userRepository;

    public RegisterUserHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }
    public Task<string> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
    {
        var user = ObjectMappings.ToUser(request.Dto);
        return _userRepository.AddUserAsync(user, cancellationToken);
    }
}