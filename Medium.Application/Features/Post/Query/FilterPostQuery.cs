using MediatR;
using Medium.Domain.Entities;

namespace Medium.Application.Features.Post.Query;

public record FilterPostQuery(string start, string finish) : IRequest<List<Maqola>>;