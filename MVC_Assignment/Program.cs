using MVC_Assignment.CustomMiddlewares;

namespace MVC_Assignment
{
    public class Program
    {
        public static void Main(string[] args)
        {

            //Configure services
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            var app = builder.Build();

            //app.UseMiddleware(typeof(RequestTiming));
           // app.UseMiddleware<RequestTiming>();


            //app.Use(

            //   async (context, next) =>
            //    {
            //        Console.WriteLine("Request received");
            //        await next.Invoke();
            //        Console.WriteLine("Response sent");
            //    }               
            //    );





            //Configure 
            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();


            //app.MapControllerRoute(
            //    name: "default",
            //    pattern: "Shop/{id?}",
            //    defaults: new { controller = "Product", action = "RedirectToLink" }
            //    );
             



            app.Run();
        }
    }
}
