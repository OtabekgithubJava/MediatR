using MediatR;
using Medium.Domain.Entities;
using Medium.Domain.Interfaces;

namespace Medium.Application.Features.User.Query;

public class GetUserByIdHandler : IRequestHandler<GetUserByIdQuery, Foydalanuvchi>
{
    private readonly IUserRepository _repo;

    public GetUserByIdHandler(IUserRepository repo)
    {
        _repo = repo;
    }

    public async Task<Foydalanuvchi> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
    {
        return await _repo.GetById(request.id);
    }
}