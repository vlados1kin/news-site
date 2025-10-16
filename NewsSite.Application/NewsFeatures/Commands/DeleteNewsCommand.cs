using MediatR;
using NewsSite.Domain.Interfaces;

namespace NewsSite.Application.NewsFeatures.Commands;

public sealed record DeleteNewsCommand(int Id) : IRequest;

public sealed class DeleteNewsCommandHandler(INewsRepository repository) : IRequestHandler<DeleteNewsCommand>
{
    public async Task Handle(DeleteNewsCommand request, CancellationToken cancellationToken)
    {
        var news = await repository.FindByIdAsync(request.Id, true, cancellationToken);

        if (news == null)
        {
            // TODO: 
            throw new NullReferenceException();
        }

        repository.Delete(news);
        
        await repository.SaveChangesAsync(cancellationToken);
    }
}