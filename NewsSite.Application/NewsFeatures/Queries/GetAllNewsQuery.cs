using AutoMapper;
using MediatR;
using NewsSite.Application.NewsFeatures.Dto;
using NewsSite.Domain.Interfaces;

namespace NewsSite.Application.NewsFeatures.Queries;

public sealed record GetAllNewsQuery(bool TrackChanges) : IRequest<IEnumerable<NewsDto>>;

public sealed class GetAllNewsQueryHandler(INewsRepository repository, IMapper mapper) : IRequestHandler<GetAllNewsQuery, IEnumerable<NewsDto>>
{
    public async Task<IEnumerable<NewsDto>> Handle(GetAllNewsQuery request, CancellationToken cancellationToken)
    {
        var news = await repository.FindAllAsync(request.TrackChanges, cancellationToken);

        return mapper.Map<IEnumerable<NewsDto>>(news);
    }
}