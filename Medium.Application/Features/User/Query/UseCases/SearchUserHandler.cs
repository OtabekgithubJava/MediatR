using MediatR;
using Medium.Domain.Entities;
using Medium.Domain.Interfaces;

namespace Medium.Application.Features.User.Query;

public class SearchUserHandler : IRequestHandler<SearchUserQuery, List<Foydalanuvchi>>
{
    private readonly IUserRepository _repo;

    public SearchUserHandler(IUserRepository repo)
    {
        _repo = repo;
    }

    public async Task<List<Foydalanuvchi>> Handle(SearchUserQuery request, CancellationToken cancellationToken)
    {
        return await _repo.Search(request.term);
    }
}