using System.Globalization;
using MediatR;
using Medium.Application.Features.User.Command;
using Medium.Domain.Entities;
using Medium.Domain.Interfaces;

namespace Medium.Application.Features.User.Handler;

public class CreateUserHandler: IRequestHandler<CreateUserCommand, int>
{
    private readonly IUserRepository _repo;

    public CreateUserHandler(IUserRepository repo)
    {
        _repo = repo;
    }


    public async Task<int> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        var yangi_foydalanuvchi = new Foydalanuvchi
        {
            Fish = request.foydalnuvchi.Fish,
            Foydalanuvchi_nomi = request.foydalnuvchi.Foydalanuvchi_nomi,
            Yaratilgan_vaqt = Convert.ToString(DateTime.UtcNow, CultureInfo.InvariantCulture)
        };

        await _repo.AddAsync(yangi_foydalanuvchi);
        return 1;
    }
}