using MediatR;
using Medium.Application.Features.Post.Command;
using Medium.Domain.Interfaces;

namespace Medium.Application.Features.Post.Handler;

public class UpdatePostHandler : IRequestHandler<UpdatePostCommand, int>
{
    private readonly IPostRepository _repo;

    public UpdatePostHandler(IPostRepository repo)
    {
        _repo = repo;
    }

    public async Task<int> Handle(UpdatePostCommand request, CancellationToken cancellationToken)
    {
        var maqola = await _repo.GetById(request.id);

        if (maqola == null)
        {
            return 0;
        }

        await _repo.UpdateAsync(request.id, request.model);

        return 1;
    }
}