using MediatR;
using Medium.Domain.Entities;

namespace Medium.Application.Features.Post.Query;

public record GetPostByIdQuery(Guid id): IRequest<Maqola>;