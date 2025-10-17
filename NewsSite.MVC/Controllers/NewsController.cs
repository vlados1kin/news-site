using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NewsSite.Application.NewsFeatures.Commands;
using NewsSite.Application.NewsFeatures.Queries;

namespace NewsSite.MVC.Controllers;

public class NewsController(IMediator mediator) : Controller
{
    [Authorize]
    public IActionResult Create()
    {
        return View(new CreateNewsCommand());
    }
    
    public async Task<IActionResult> Details(GetNewsByIdQuery query)
    {
        var news = await mediator.Send(query);
    
        if (news == null)
        {
            return NotFound();
        }
    
        return View(news);
    }
    
    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateNewsCommand command)
    {
        if (!ModelState.IsValid) return View(command);
 
        var id = await mediator.Send(command);

        return RedirectToAction("Details", "News", new { id });
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> Edit(GetNewsByIdQuery query)
    {
        var news = await mediator.Send(query);
    
        if (news == null)
        {
            return NotFound();
        }

        var model = new UpdateNewsCommand
        {
            Id = news.Id,
            Title = news.Title,
            Subtitle = news.Subtitle,
            Content = news.Content
        };
    
        return View(model);
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(UpdateNewsCommand command)
    {
        if (!ModelState.IsValid) return View(command);
        
        var id = await mediator.Send(command);

        return RedirectToAction("Details", "News", new { id });
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Delete(DeleteNewsCommand command)
    {
        await mediator.Send(command);
        
        return RedirectToAction("Index", "Home");
    }
}