using MediatR;
using Medium.Application.Features.User.Query;
using Medium.Domain.Entities;
using Medium.Domain.Interfaces;

namespace Medium.Application.Features.Post.Query;

public class GetPostHandler : IRequestHandler<GetPostQuery, List<Maqola>>
{
    private readonly IPostRepository _repo;

    public GetPostHandler(IPostRepository repo)
    {
        _repo = repo;
    }


    public async Task<List<Maqola>> Handle(GetPostQuery request, CancellationToken cancellationToken)
    {
        return await _repo.GetAllAsync();
    }
}