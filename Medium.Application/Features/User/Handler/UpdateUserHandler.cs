using MediatR;
using Medium.Application.Features.User.Command;
using Medium.Domain.Interfaces;

namespace Medium.Application.Features.User.Handler;

public class UpdateUserHandler : IRequestHandler<UpdateUserCommand, int>
{
    private readonly IUserRepository _repo;

    public UpdateUserHandler(IUserRepository repo)
    {
        _repo = repo;
    }

    public async Task<int> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        var foydalanuvchi = await _repo.GetById(request.id);

        if (foydalanuvchi == null)
        {
            return 0;
        }

        await _repo.UpdateAsync(request.id, request.model);

        return 1;
    }
}