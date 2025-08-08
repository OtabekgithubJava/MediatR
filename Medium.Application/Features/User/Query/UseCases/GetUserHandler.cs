using MediatR;
using Medium.Domain.Entities;
using Medium.Domain.Interfaces;

namespace Medium.Application.Features.User.Query;

public class GetUserHandler : IRequestHandler<GetUserQuery, List<Foydalanuvchi>>
{
    private readonly IUserRepository _repo;

    public GetUserHandler(IUserRepository repo)
    {
        _repo = repo;
    }

    public async Task<List<Foydalanuvchi>> Handle(GetUserQuery request, CancellationToken cancellationToken)
    {
        return await _repo.GetAllAsync();
    }
}