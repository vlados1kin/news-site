using MediatR;
using NewsSite.Domain.Exceptions;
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
            throw new NotFoundException($"News with id {request.Id} does not exist in the database.");
        }

        repository.Delete(news);
        
        await repository.SaveChangesAsync(cancellationToken);
    }
}