using CricketScoringApp.Controllers;
using CricketScoringApp.Dto;

namespace CricketScoringApp.Middleware;

public class WebUserContextMiddleware
{
    public const string Key = "WebUserContext";

    private readonly RequestDelegate _next;

    public WebUserContextMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var webUserContext = context.Session.Get<WebUserContext>(Key);

        if (webUserContext != null)
        {
            context.Items[Key] = webUserContext;
        }

        await _next(context);
    }
}
