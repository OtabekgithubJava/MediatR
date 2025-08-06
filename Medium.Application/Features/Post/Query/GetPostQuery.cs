using MediatR;
using Medium.Domain.Entities;

namespace Medium.Application.Features.Post.Query;

public record GetPostQuery: IRequest<List<Maqola>>;