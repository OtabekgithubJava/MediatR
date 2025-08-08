using MediatR;
using Medium.Domain.Entities;
using Medium.Domain.Interfaces;

namespace Medium.Application.Features.Post.Query;

public class FilterPostHandler : IRequestHandler<FilterPostQuery, List<Maqola>>
{
    private readonly IPostRepository _repo;

    public FilterPostHandler(IPostRepository repo)
    {
        _repo = repo;
    }

    public async Task<List<Maqola>> Handle(FilterPostQuery request, CancellationToken cancellationToken)
    {
        return await _repo.FilterByDate(request.start, request.finish);
    }
}