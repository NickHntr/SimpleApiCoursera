using System.Diagnostics;
namespace ApiFinal.MiddleWares;

//Simple console loger
public class MyLoggerMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = new Stopwatch();
        stopwatch.Start();
        try
        {
            await next(context);
        }
        finally
        {
            var time = stopwatch.ElapsedMilliseconds;
            stopwatch.Reset();
            System.Console.
            WriteLine($"PATH: **{context.Request.Path}** METHOD: **{context.Request.Method}**  RESPONDED WITH CODE:{context.Response.StatusCode} IN {time} MILLISECONDS");
        }
        
    }

    

}
