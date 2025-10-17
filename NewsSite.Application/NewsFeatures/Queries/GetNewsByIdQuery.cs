using AutoMapper;
using MediatR;
using NewsSite.Application.NewsFeatures.Dto;
using NewsSite.Domain.Interfaces;

namespace NewsSite.Application.NewsFeatures.Queries;

public sealed record GetNewsByIdQuery(int Id, bool TrackChanges = false) : IRequest<NewsDto?>;

public sealed class GetNewsByIdQueryHandler(INewsRepository repository, IMapper mapper) : IRequestHandler<GetNewsByIdQuery, NewsDto?>
{
    public async Task<NewsDto?> Handle(GetNewsByIdQuery request, CancellationToken cancellationToken)
    {
        var news = await repository.FindByIdAsync(request.Id, request.TrackChanges, cancellationToken);

        return news == null ? null : mapper.Map<NewsDto>(news);
    }
}