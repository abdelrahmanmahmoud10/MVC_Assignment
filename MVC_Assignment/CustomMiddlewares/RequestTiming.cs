using System.Diagnostics;

namespace MVC_Assignment.CustomMiddlewares
{
    public class RequestTiming
    {
        private readonly RequestDelegate _next;
        public RequestTiming(RequestDelegate next)
        {
            _next = next;

        }

        //public async Task InvokeAsync(HttpContext context)
        //{
        //    var stopwatch = Stopwatch.StartNew();
        //    await context.Response.WriteAsync("StopWatch started");

        //    await _next.Invoke(context);

        //    stopwatch.Stop();
        //    Console.WriteLine("Taken Time" + stopwatch.ElapsedMilliseconds + " ms");

        //}

    }
}
