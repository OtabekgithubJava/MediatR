using System.Globalization;
using MediatR;
using Medium.Application.Features.Post.Command;
using Medium.Domain.Entities;
using Medium.Domain.Interfaces;

namespace Medium.Application.Features.Post.Handler;

public class AddPostHandler : IRequestHandler<AddPostCommand, int>
{
    private readonly IPostRepository _repo;

    public AddPostHandler(IPostRepository repo)
    {
        _repo = repo;
    }


    public async Task<int> Handle(AddPostCommand request, CancellationToken cancellationToken)
    {
        var yangi_maqola = new Maqola
        {
            Sarlavha = request.maqola.Sarlavha,
            Muallif_id = request.maqola.Muallif_id,
            Matn = request.maqola.Matn,
            Yaratilgan_vaqt = Convert.ToString(DateTime.UtcNow, CultureInfo.InvariantCulture)
        };

        await _repo.AddAsync(yangi_maqola);
        return 1;
    }
    
    
}