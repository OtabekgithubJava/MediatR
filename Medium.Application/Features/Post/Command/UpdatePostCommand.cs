using MediatR;
using Medium.Application.DTOs;

namespace Medium.Application.Features.Post.Command;

public record UpdatePostCommand(Guid id, PostDTO model) : IRequest<int>;