using MediatR;
using Medium.Application.DTOs;

namespace Medium.Application.Features.User.Command;

public record UpdateUserCommand(Guid id, UserDTO model): IRequest<int>;