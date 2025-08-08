using MediatR;
using Medium.Application.Features.User.Command;
using Medium.Domain.Interfaces;

namespace Medium.Application.Features.User.Handler;

public class DeleteUserHandler : IRequestHandler<DeleteUserCommand, int>
{
    private readonly IUserRepository _repo;

    public DeleteUserHandler(IUserRepository repo)
    {
        _repo = repo;
    }

    public async Task<int> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
    {
        var foydalanuvchi = await _repo.GetById(request.id);

        if (foydalanuvchi == null)
        {
            return 0;
        }

        await _repo.DeleteAsync(request.id);

        return 1;
    }
}