using company.PL.Models;
using company.PL.Services;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Text;

namespace company.PL.Controllers
{
    public class HomeController : Controller
    {
        /*
        private readonly ILogger<HomeController> _logger;

        public readonly IScopedService ScopedService01;
        public readonly IScopedService ScopedService02;
        public readonly ISingeltonService SingletonService01;
        public readonly ISingeltonService SingletonService02;
        public readonly ITransentService TransentService01;
        public readonly ITransentService TransentService02;

        public HomeController(ILogger<HomeController> logger ,IScopedService ScopedService01,
            IScopedService ScopedService02,
            ITransentService TransentService01,
            ITransentService TransentService02,
            ISingeltonService SingletonService01,
            ISingeltonService SingletonService02)
            
        {
            _logger = logger;
            this.ScopedService01 = ScopedService01;
            this.ScopedService02 = ScopedService02;
            this.TransentService01 = TransentService01;
            this.TransentService02 = TransentService02;
            this.SingletonService01 = SingletonService01;
            this.SingletonService02 = SingletonService02;

        }

        public string  Test()
        {
            StringBuilder sb = new StringBuilder();

            sb.Append($"ScopedService01 ::  {ScopedService01.GetGuid()}\n ");
            sb.Append($"ScopedService02 ::  {ScopedService02.GetGuid()}\n\n ");
            sb.Append($"TransentService01 ::  {TransentService01.GetGuid()}\n ");
            sb.Append($"TransentService02 ::   {TransentService02.GetGuid()}\n\n ");
            sb.Append($"SingletonService01 ::   {SingletonService01.GetGuid()}\n ");
            sb.Append($"SingletonService02 :: { SingletonService02.GetGuid() }\n \n");

            return sb.ToString();
        }
        */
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
