using company.PL.Dtos;
using company.PLL.Interfaces;
using company.PLL.Repositories;
using Microsoft.AspNetCore.Mvc;
using company.DAL.Models;

namespace company.PL.Controllers
{
    public class DepartmentController : Controller
    {

     // private readonly IDepartmentRepository _departmentRepository;
        private readonly IUnitOfWork _unitOfWork;

        public DepartmentController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {

            var departments = await _unitOfWork.DepartmentRepository.GetAllAsync();

            return View(departments);

        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreatDepartmentDto Model)
        {
            if (ModelState.IsValid)
            {
                var Department = new Department()
                {
                    Code = Model.Code,
                    Name = Model.Name,
                    CreatAt = Model.CreatAt

                };

               await _unitOfWork.DepartmentRepository.AddAsync(Department);
               var count = await _unitOfWork.CompleteAsync();

                if (count > 0)
                {
                    return RedirectToAction(nameof(Index));
                }

            }

            return View();
        }

        [HttpGet]
        public async Task< IActionResult> Details(int? id , string viewName = "Details")
        {
            if (id == null)
            {
                return BadRequest("invalid id");
            }

            var Department = await _unitOfWork.DepartmentRepository.GetAsync(id.Value);

            if (Department == null)
            {
                return NotFound(new { StatusCode = 404, Message = $"Department with Id {id} is not found" });
            }

            return View(viewName, Department);

        }
        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
       {
            /*
            if (id == null)
            {
                return BadRequest("invalid id");

            }

            var Department = _departmentRepository.Get(id.Value);
            if (Department == null)
            {
                return BadRequest(new { statusCode = 404, message = $"Department with Id {id} is not found" });
            }
        */

            return await Details( id, "Edit");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute] int id, Department department)
        {
            if (ModelState.IsValid)
            {
                if (id != department.Id) return BadRequest("Invalid Id");
                _unitOfWork.DepartmentRepository.Update(department);
                var count = await _unitOfWork.CompleteAsync();
                if (count > 0)
                {
                    return RedirectToAction(nameof(Index));

                }
            }
            return View(department);

        }


        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            /*
            if (id == null) { return BadRequest("Invalid id"); }

            var department = _departmentRepository.Get(id.Value);
            if (department == null) { return NotFound("Department not found"); }

           */
            return await  Details(id, "Delete");

        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete([FromRoute] int id, Department department)
        {
            if (ModelState.IsValid)
            {

                if (department.Id != id) { return BadRequest("Invalid department id"); }
                _unitOfWork.DepartmentRepository.Delete(department);
                var count = await _unitOfWork.CompleteAsync();
                if (count > 0)
                {
                    return RedirectToAction(nameof(Index));
                }

            }

            return View();
        }
    }
}
