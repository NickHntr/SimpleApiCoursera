using System;
namespace ApiFinal.MiddleWares;

public static class MiddleWareExtensions
{
    public static IApplicationBuilder UseMyLogger(this IApplicationBuilder app)
    {
        return app.UseMiddleware<MyLoggerMiddleware>();
    }

    public static IApplicationBuilder UseMyExeptionHandling(this IApplicationBuilder app)
    {
        return app.UseMiddleware<MyErrorHandlingMiddleware>();
    }

    public static IApplicationBuilder UseMyAuthorization(this IApplicationBuilder app)
    {
        return app.UseMiddleware<MyAuthorizationMiddleware>();
    }
}
