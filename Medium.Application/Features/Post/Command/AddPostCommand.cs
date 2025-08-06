using MediatR;
using Medium.Application.DTOs;

namespace Medium.Application.Features.Post.Command;

public record AddPostCommand(PostDTO maqola): IRequest<int>;