using Microsoft.AspNetCore.Mvc;
using MVC_Assignment.Models;

namespace MVC_Assignment.Controllers
{
    public class ProductController : Controller
    {
        [HttpGet]
        //public string Index()
        //{
        //    return "Hello from Product Controller";
        //}



        //public ContentResult Index()
        //{
        //    ContentResult result = new ContentResult()
        //    {
        //        Content = "<h1>Hello</h1>",
        //        ContentType = "text/html",
        //        StatusCode = 200
        //    };

        //   return result;
        //}

        public ContentResult Index()
        {
            return Content("<h1> Hello.. </h2>", "text/html");
        }


        //public ViewResult Index ()
        //{
        //    return View();


        //[NonAction]
        //public int Help()
        //{
        //    return 100;
        //}

        //public JsonResult GetProducts()
        //{
        //    var products = new List<Product>()
        //    {
        //        new Product(){Id=1, Name="Pen"},
        //        new Product(){Id=2, Name="Pencil"},
        //        new Product(){Id=3, Name="Eraser"}
        //    };
        //    return Json(products);
        //}


        //public BadRequestResult GetProductById(int id)
        //{      
        //        return BadRequest();          
        //}


        public IActionResult GetProductById(int id)
        {
            if (id < 0)
            {
                return BadRequest();
            }
            else if (id == 0)
            {
                return RedirectToAction(nameof(Index));
            }
            else if (id > 100)
            {
                return NotFound();
            }
            else
            {
                return Json(new Product() { Id = id, Name = "Laptop " });
            }
        }

        public IActionResult RedirectToLink()
        {
            return Redirect("https://woocommerce.github.io");
        }

        public IActionResult DownloadFile()
        {
            var file = System.IO.File.ReadAllBytes("wwwroot/PDF/project.pdf");
            return File(file, "application/pdf", "ProjectDS.pdf");
        }

    }
}
