using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace HabitManager.WebApp.Filters;

public sealed class RedirectOnUnauthorizedApiFilter : IAsyncExceptionFilter  // saģenerēja MI
{
    public Task OnExceptionAsync(ExceptionContext context)
    {
        if (context.HttpContext.Items.ContainsKey("UnauthorizedApiCall"))  // ķeram izņēmumu un pārbaudam, vai ir šāds karogs pieprasījumā
        {
            var request = context.HttpContext.Request;
            var returnUrl = request.Path + request.QueryString;

            context.Result = new RedirectToActionResult("Login", "Account", new { returnUrl });  // uz metodi Login kontrollerā AccountController
            context.ExceptionHandled = true;
        }

        return Task.CompletedTask;
    }
}
