using MediatR;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using NewsSite.Domain.Exceptions;
using NewsSite.Domain.Interfaces;

namespace NewsSite.Application.NewsFeatures.Commands;

public sealed record UpdateNewsCommand : IRequest<int>
{
    public int Id { get; init; }
    
    public string Title { get; init; } = string.Empty;

    public IFormFile? ImageFile { get; init; }
    
    public string Subtitle { get; init; } = string.Empty;

    public string Content { get; init; } = string.Empty;
}

public sealed class UpdateNewsCommandHandler(INewsRepository repository, IWebHostEnvironment env) : IRequestHandler<UpdateNewsCommand, int>
{
    public async Task<int> Handle(UpdateNewsCommand request, CancellationToken cancellationToken)
    {
        var news = await repository.FindByIdAsync(request.Id, true, cancellationToken);

        if (news == null)
        {
            throw new NotFoundException($"News with id {request.Id} does not exist in the database.");
        }
        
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

        news.Title = request.Title;
        news.Subtitle = request.Subtitle;
        news.Content = request.Content;

        await repository.SaveChangesAsync(cancellationToken);

        return news.Id;
    }
}