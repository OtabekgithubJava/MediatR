using MediatR;
using Medium.Domain.Entities;

namespace Medium.Application.Features.Post.Query;

public record SearchPostQuery(string term): IRequest<List<Maqola>>;