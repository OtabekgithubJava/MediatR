using MediatR;

namespace Medium.Application.Features.User.Command;

public record DeleteUserCommand(Guid id): IRequest<int>;