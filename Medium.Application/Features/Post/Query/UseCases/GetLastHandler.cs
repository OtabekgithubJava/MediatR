using MediatR;
using Medium.Domain.Entities;
using Medium.Domain.Interfaces;

namespace Medium.Application.Features.Post.Query;

public class GetLastHandler : IRequestHandler<GetLastQuery, List<Maqola>>
{
    private readonly IPostRepository _repo;

    public GetLastHandler(IPostRepository repo)
    {
        _repo = repo;
    }

    public async Task<List<Maqola>> Handle(GetLastQuery request, CancellationToken cancellationToken)
    {
        return await _repo.GetLatest();
    }
}