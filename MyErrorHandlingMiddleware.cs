using System;

namespace ApiFinal.MiddleWares;

//Simple error handling middleware for catching unexpected errors.
public class MyErrorHandlingMiddleware(RequestDelegate next)
{

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception exception)
        {
            System.Console.WriteLine(exception);

            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            await context.Response.WriteAsJsonAsync(new
            {
                error = "Something went wrong!."
            });
        }
    }
}

                
                
