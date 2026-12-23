using Microsoft.AspNetCore.Mvc;
using MVC_Test_S01.Models;
using System.Reflection.Metadata.Ecma335;

namespace MVC_Test_S01.Controllers
{
    public class ProductController1 : Controller
    {
        //Action
        [HttpGet] // Default is Get
        // Get => BaseUrl/Product/Index
        public IActionResult Index()
        {
            //ContentResult contentresult = new ContentResult()
            //{
            //  Content = "<h1>Ahmed Gafar</h1>",
            //  StatusCode = 200,
            //  ContentType = "text/html"
            //};
            return Content("<h1> Ahmed Gafar </h1>", "text/html");
        }
        [HttpGet]
        public IActionResult GetProduct()
        {
            var Products = new List<Product>
            {
                new Product{Id = 1,Name = "Product 1"},
                new Product{Id = 2 , Name = "Product 2"}
            };
            return Json(Products);
            return RedirectToAction("Index");
        }

        // if id < 0 => Bad Request
        // id == 0 redirect to home/index
        // id < 0 => Not found 
      
        [HttpGet]
        public IActionResult GetProductById(int Id)
        {
            if (Id < 0) return BadRequest();
            else if (Id == 0) return RedirectToAction(nameof(Index));
            else if (Id < 10) return NotFound();
            else return Json(new Product { Id = 10, Name = "LapTop" });
        }

        public IActionResult FileAction()
        {
            var fileBytes = System.IO.File.ReadAllBytes("wwwroot/Files/MVC-Session01.pptx");
            return File(fileBytes, "application/pptx,MVC-Session01.pptx");
        }

        public IActionResult Redircttolink()
        {
            return Redirect("https://www.google.com");
        }

    }
}
