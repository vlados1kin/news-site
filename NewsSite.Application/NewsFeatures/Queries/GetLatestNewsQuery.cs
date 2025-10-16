using AutoMapper;
using MediatR;
using NewsSite.Application.NewsFeatures.Dto;
using NewsSite.Domain.Interfaces;

namespace NewsSite.Application.NewsFeatures.Queries;

public sealed record GetLatestNewsQuery(int Quantity, bool TrackChanges) : IRequest<IEnumerable<NewsDto>>;

public sealed class GetLatestNewsQueryHandler(INewsRepository repository, IMapper mapper) : IRequestHandler<GetLatestNewsQuery, IEnumerable<NewsDto>>
{
    public async Task<IEnumerable<NewsDto>> Handle(GetLatestNewsQuery request, CancellationToken cancellationToken)
    {
        var news = await repository.GetLatestNewsAsync(request.Quantity, request.TrackChanges, cancellationToken);

        return mapper.Map<IEnumerable<NewsDto>>(news);
    }
}