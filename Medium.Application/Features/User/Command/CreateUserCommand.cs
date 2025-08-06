using MediatR;
using Medium.Application.DTOs;

namespace Medium.Application.Features.User.Command;

public record CreateUserCommand(UserDTO foydalnuvchi): IRequest<int>;