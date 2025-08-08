using MediatR;
using Medium.Domain.Entities;

namespace Medium.Application.Features.Post.Query;

public record GetLastQuery: IRequest<List<Maqola>>;