using System;

namespace ApiFinal.MiddleWares;


public class MyAuthorizationMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context)
    {
        if (context.Request.Path == "/unauthorized")
        {
            if (!context.Response.HasStarted)
            {
                context.Response.StatusCode = 401;
                await context.Response.WriteAsync("Unauthorized Access");
            }
            return;
        }
        await next(context);

    }
}