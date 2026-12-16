using Microsoft.AspNetCore.Mvc;
using MVC_Assignment.Models;

namespace MVC_Assignment.Controllers
{
    // [Route("Shop")]   //Convention routing can't be used with this controller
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




        [HttpGet("GetProducts")]  //BaseUrl/GetProducts
        public JsonResult GetProducts()
        {
            var products = new List<Product>()
            {
                new Product(){Id=1, Name="Pen"},
                new Product(){Id=2, Name="Pencil"},
                new Product(){Id=3, Name="Eraser"}
            };
            return Json(products);
        }


        //public BadRequestResult GetProductById(int id)
        //{      
        //        return BadRequest();          
        //}


        [HttpGet("GetProductById/{id:int?}")]  //BaseUrl/GetProductById/id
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



        [HttpGet("Redirect")]  //BaseUrl/Redirect

        public IActionResult RedirectToLink()
        {
            return Redirect("https://woocommerce.github.io");
        }


        [HttpGet("Downloadfiles")]
        public IActionResult DownloadFile()
        {
            var file = System.IO.File.ReadAllBytes("wwwroot/PDF/project.pdf");
            return File(file, "application/pdf", "ProjectDS.pdf");
        }


        //BaseURL/Product/GetProductByCode/11 
        public IActionResult GetProductByCode(int code) //0
        {
            return Json(new Product() { Code = "CF001", Name = "Iphone" });
        }


        //[HttpGet("Search/{Code:int}/{name}")]  
        //public IActionResult Search(SearchModel searchmodel) 
        //{
        //    return Json(new Product() {Id=1, Code = "IP001", Name = "Iphone" });
        //}


        public IActionResult Search ([FromQuery]int id, string name )
        {
            return Json(new { Id = id, Code = "IP001", Name = "Iphone" });
        }

       




    }
}
