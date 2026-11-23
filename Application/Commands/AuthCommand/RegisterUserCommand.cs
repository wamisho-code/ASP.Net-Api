using AspApi.Dto;
using MediatR;

namespace AspApi.Application.Commands;

public record RegisterUserCommand(RegisterDto Dto):IRequest<string>;