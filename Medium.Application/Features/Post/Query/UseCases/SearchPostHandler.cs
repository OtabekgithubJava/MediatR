using MediatR;
using Medium.Domain.Entities;
using Medium.Domain.Interfaces;

namespace Medium.Application.Features.Post.Query;

public class SearchPostHandler : IRequestHandler<SearchPostQuery, List<Maqola>>
{
    private readonly IPostRepository _repo;

    public SearchPostHandler(IPostRepository repo)
    {
        _repo = repo;
    }

    public async Task<List<Maqola>> Handle(SearchPostQuery request, CancellationToken cancellationToken)
    {
        return await _repo.Search(request.term);
    }
}