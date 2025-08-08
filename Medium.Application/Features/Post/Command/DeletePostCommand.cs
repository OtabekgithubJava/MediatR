using MediatR;

namespace Medium.Application.Features.Post.Command;

public record DeletePostCommand(Guid id) : IRequest<int>;