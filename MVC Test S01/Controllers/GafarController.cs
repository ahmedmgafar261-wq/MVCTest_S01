using Microsoft.AspNetCore.Mvc;

namespace MVC_Test_S01.Controllers
{
    public class GafarController : Controller
    {
       public IActionResult Index()
       { 
         return View();
       }


    }
}
