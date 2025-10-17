using MediatR;
using Microsoft.AspNetCore.Mvc;
using NewsSite.Application.AccountFeatures.Commands;

namespace NewsSite.MVC.Controllers;

public class AccountController(IMediator mediator) : Controller
{
    [HttpGet]
    public IActionResult Register() => View();
    
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterUserCommand command)
    {
        if (!ModelState.IsValid) return View(command);

        var result = await mediator.Send(command);

        if (result.Succeeded)
        {
            return RedirectToAction("Index", "Home");
        }

        foreach (var error in result.Errors)
        {
            ModelState.AddModelError(string.Empty, error.Description);
        }

        return View(command);
    }

    [HttpGet]
    public IActionResult Login() => View();
    
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LogInCommand command)
    {
        if (!ModelState.IsValid) return View(command);

        var result = await mediator.Send(command);

        if (result.Succeeded)
        {
            return RedirectToAction("Index", "Home");
        }
        
        ModelState.AddModelError(string.Empty, "Invalid login attempt.");
        return View(command);
    }
    
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout(string returnUrl)
    {
        var result = await mediator.Send(new LogOutCommand());
        
        return result ? RedirectToAction("Index", "Home") : Redirect(returnUrl);
    }
}