using MediatR;
using Medium.Application.Features.Post.Command;
using Medium.Domain.Interfaces;

namespace Medium.Application.Features.Post.Handler;

public class DeletePostHandler : IRequestHandler<DeletePostCommand, int>
{
    private readonly IPostRepository _repo;

    public DeletePostHandler(IPostRepository repo)
    {
        _repo = repo;
    }

    public async Task<int> Handle(DeletePostCommand request, CancellationToken cancellationToken)
    {
        var maqola = await _repo.GetById(request.id);

        if (maqola == null)
        {
            return 0;
        }

        await _repo.DeleteAsync(request.id);

        return 1;
    }
}