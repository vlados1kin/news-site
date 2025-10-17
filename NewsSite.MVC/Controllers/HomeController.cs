using MediatR;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using NewsSite.Application.NewsFeatures.Queries;

namespace NewsSite.MVC.Controllers;

public class HomeController(IMediator mediator) : Controller
{
    public async Task<IActionResult> Index()
    {
        var latestNews = await mediator.Send(new GetLatestNewsQuery(3, false));
        
        return View(latestNews);
    }

    public async Task<IActionResult> All()
    {
        var news = await mediator.Send(new GetAllNewsQuery(false));

        return View(news);
    }
    
    [HttpPost]
    public IActionResult SetLanguage(string culture, string returnUrl)
    {
        Response.Cookies.Append(
            CookieRequestCultureProvider.DefaultCookieName,
            CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(culture)),
            new CookieOptions { Expires = DateTimeOffset.UtcNow.AddYears(1) }
        );

        return LocalRedirect(returnUrl);
    }
}