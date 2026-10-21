using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace CricketScoringApp.Middleware;

// ViewData doesn't exist at middleware time, so this copies the value to it before the view renders.
public class WebUserContextViewDataFilter : IResultFilter
{
    public void OnResultExecuting(ResultExecutingContext context)
    {
        if (context.Controller is Controller controller &&
            context.HttpContext.Items.TryGetValue(WebUserContextMiddleware.Key, out var webUserContext))
        {
            controller.ViewData[WebUserContextMiddleware.Key] = webUserContext;
        }
    }

    public void OnResultExecuted(ResultExecutedContext context)
    {
    }
}
