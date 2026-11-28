using company.PLL.Interfaces;
using company.PLL.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace company.PL.Controllers
{
    public class DepartmentController : Controller
    {

        private readonly IDepartmentRepository _departmentRepository;

        public DepartmentController(IDepartmentRepository departmentRepository ) 
        { 
            _departmentRepository = departmentRepository;

        }

        [HttpGet]
        public IActionResult Index()
        {
            
            var departments = _departmentRepository.GetAll();

            return View(departments);

        }
    }
}
