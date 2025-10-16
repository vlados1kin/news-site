using MediatR;
using Microsoft.AspNetCore.Mvc;
using NewsSite.Application.NewsFeatures.Commands;

namespace NewsSite.MVC.Controllers;

public sealed class AdminController(IMediator mediator) : Controller
{
    public IActionResult Create()
    {
        return View(new CreateNewsCommand());
    }
    
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateNewsCommand command)
    {
        if (!ModelState.IsValid) return View(command);
 
        var id = await mediator.Send(command);

        return RedirectToAction("Details", "News", new { id });
    }

    [HttpPost]
    public async Task<IActionResult> Delete(DeleteNewsCommand command)
    {
        await mediator.Send(command);
        
        return RedirectToAction("Index", "Home");
    }
}