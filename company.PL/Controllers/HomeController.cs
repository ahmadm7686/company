using company.PL.Models;
using company.PL.Services;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Text;

namespace company.PL.Controllers
{
    public class HomeController : Controller
    {
        
        private readonly ILogger<HomeController> _logger;

        public readonly IScopedService ScopedService01;
        public readonly IScopedService ScopedService02;
       

        public HomeController(ILogger<HomeController> logger ,IScopedService ScopedService01,
            IScopedService ScopedService02)
           
            
        {
            _logger = logger;
            this.ScopedService01 = ScopedService01;
            this.ScopedService02 = ScopedService02;
            

        }

        public string  Test()
        {
            StringBuilder sb = new StringBuilder();

            sb.Append($"ScopedService01 ::  {ScopedService01.GetGuid()}\n ");
            sb.Append($"ScopedService02 ::  {ScopedService02.GetGuid()}\n\n ");
            
            return sb.ToString();
        }
        
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
