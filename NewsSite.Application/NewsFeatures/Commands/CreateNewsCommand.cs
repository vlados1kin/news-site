using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Http;
using NewsSite.Domain.Models;
using Microsoft.AspNetCore.Hosting;
using NewsSite.Domain.Interfaces;

namespace NewsSite.Application.NewsFeatures.Commands;

public sealed record CreateNewsCommand : IRequest<int>
{
    public string Title { get; init; } = string.Empty;
    
    public IFormFile? ImageFile { get; init; }

    public string Subtitle { get; init; } = string.Empty;

    public string Content { get; init; } = string.Empty;
}

public sealed class CreateNewsCommandHandler(INewsRepository repository, IMapper mapper, IWebHostEnvironment env) : IRequestHandler<CreateNewsCommand, int>
{
    public async Task<int> Handle(CreateNewsCommand request, CancellationToken cancellationToken)
    {
        var news = mapper.Map<News>(request);

        if (request.ImageFile != null)
        {
            var uploadsFolder = Path.Combine(env.WebRootPath, "images/news");
            var uniqueFileName = Guid.NewGuid() + "_" + request.ImageFile.FileName;
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);
            await using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await request.ImageFile.CopyToAsync(fileStream, cancellationToken);
            }
            news.ImageUrl = "/images/news/" + uniqueFileName;
        }

        repository.Create(news);
        
        await repository.SaveChangesAsync(cancellationToken);
        
        return news.Id;
    }
}