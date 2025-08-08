using MediatR;
using Medium.Domain.Entities;
using Medium.Domain.Interfaces;

namespace Medium.Application.Features.User.Query;

public class GetTopUserHandler: IRequestHandler<GetTopUserQuery, List<Foydalanuvchi>>
{
    private readonly IUserRepository _repo;

    public GetTopUserHandler(IUserRepository repo)
    {
        _repo = repo;
    }

    public async Task<List<Foydalanuvchi>> Handle(GetTopUserQuery request, CancellationToken cancellationToken)
    {
        return await _repo.GetTop3();
    }
}