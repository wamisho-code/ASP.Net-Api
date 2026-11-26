using AspApi.Dto;
using MediatR;

namespace AspApi.Application.Commands;

public record LoginUserCommand(LoginRequestDto dto):IRequest<LoginResponseDto>;