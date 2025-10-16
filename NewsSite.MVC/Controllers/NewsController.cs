using MediatR;
using Microsoft.AspNetCore.Mvc;
using NewsSite.Application.NewsFeatures.Commands;
using NewsSite.Application.NewsFeatures.Queries;

namespace NewsSite.MVC.Controllers;

public class NewsController(IMediator mediator) : Controller
{
    public async Task<IActionResult> Details(GetNewsByIdQuery query)
    {
        var news = await mediator.Send(query);
    
        if (news == null)
        {
            return NotFound();
        }
    
        return View(news);
    }

    public async Task<IActionResult> Delete(DeleteNewsCommand command)
    {
        await mediator.Send(command);
        
        return RedirectToAction("Index", "Home");
    }
}