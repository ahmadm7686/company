using company.PL.Dtos;
using company.PLL.Interfaces;
using company.PLL.Repositories;
using Microsoft.AspNetCore.Mvc;
using company.DAL.Models;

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

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(CreatDepartmentDto Model)
        {
            if (ModelState.IsValid)
            {
                var Department = new Department()
                {
                    Code = Model.Code,
                    Name = Model.Name,
                    CreatAt = Model.CreatAt

                };

                int count = _departmentRepository.Add(Department);

                if(count > 0 )
                {
                    return RedirectToAction(nameof(Index));
                }   
                
            }

            return View();
        }


    }
}
