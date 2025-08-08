using MediatR;
using Medium.Domain.Entities;
using Medium.Domain.Interfaces;

namespace Medium.Application.Features.Post.Query;

public class GetPostByIdHandler: IRequestHandler<GetPostByIdQuery, Maqola>
{
    private readonly IPostRepository _repo;

    public GetPostByIdHandler(IPostRepository repo)
    {
        _repo = repo;
    }

    public async Task<Maqola> Handle(GetPostByIdQuery request, CancellationToken cancellationToken)
    {
        return await _repo.GetById(request.id);
    }
}