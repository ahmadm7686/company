using AutoMapper;
using company.DAL.Data.Migrations;
using company.DAL.Models;
using company.PL.Dtos;
using company.PL.Helpers;
using company.PLL.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace company.PL.Controllers
{
    public class EmployeeController : Controller
    {
        //private readonly IEmployeeRebository _employeeRepository;
        // private readonly IDepartmentRepository _departmentRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public EmployeeController(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
         
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? search)
        {
            //reference from class can refer to object from child or something
            IEnumerable<Employee> employees;

            if (string.IsNullOrEmpty(search))
            {
                 employees = await _unitOfWork.EmployeeRepository.GetAllAsync();

            }
            else
            {
                 employees = await _unitOfWork.EmployeeRepository.GetByNameAsync(search);
            }     

            return View(employees);

        }

        [HttpGet]
        public IActionResult Create()
        {
            //var departments = _departmentRepository.GetAll();
            //ViewData["Departments"] = departments;

            return View();
        }

        [HttpPost]
        public async Task <IActionResult> Create(CreateEmployeeDto Model)
        {
            if (ModelState.IsValid)
            {
                if(Model.Image is not null)
                {
                   Model.ImageName = DocumentSettings.UploadFile(Model.Image, "images");
                }



                var Employee = _mapper.Map<Employee>(Model);

                await _unitOfWork.EmployeeRepository.AddAsync(Employee);
                var count = await _unitOfWork.CompleteAsync();

                if (count > 0)
                {
                    TempData["Message"] = "Employee created successfully";
                    return RedirectToAction(nameof(Index));
                }

            }

            return View(Model);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int? id, string viewName = "Details")
        {
            

            if (id == null) { return BadRequest("invalid id"); }
 
            var Employee = await _unitOfWork.EmployeeRepository.GetAsync(id.Value);

            if (Employee == null) { return NotFound(new { StatusCode = 404, Message = $"Employee with Id {id} is not found" }); }

            return View(viewName, Employee);

        }
        [HttpGet]
        public async Task <IActionResult> Edit(int? id)
        {

            //var departments = _departmentRepository.GetAll();
            //ViewData["Departments"] = departments;

            if (id == null) { return BadRequest("invalid id"); }

            var Employee = await _unitOfWork.EmployeeRepository.GetAsync(id.Value);
            if (Employee == null) { return BadRequest(new { statusCode = 404, message = $"Employee with Id {id} is not found" }); }

            var EmployeeDto = _mapper.Map<CreateEmployeeDto>(Employee);

            return View(EmployeeDto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute] int id, CreateEmployeeDto Model)
        {
            if (ModelState.IsValid)
            {
                if(Model.ImageName is not null&& Model.Image is not null)
                {
                    DocumentSettings.DeleteFile("images", Model.ImageName);
                    
                }
                if(Model.Image is not null)
                {
                   Model.ImageName = DocumentSettings.UploadFile(Model.Image, "images");
                }
                
                // if (Model.Id != id) { return BadRequest("Invalid employee id"); }
                var Employee = _mapper.Map<Employee>(Model);
                Employee.Id = id;

                _unitOfWork.EmployeeRepository.Update(Employee);
                var count = await _unitOfWork.CompleteAsync();
                if (count > 0)
                {
                    return RedirectToAction(nameof(Index));

                }
            }
            return View(Model);

        }


        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            /*
            if (id == null) { return BadRequest("Invalid id"); }

            var department = _departmentRepository.Get(id.Value);
            if (department == null) { return NotFound("Department not found"); }

           */
            return await Details(id, "Delete");

        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete([FromRoute] int id, Employee employee)
        {

           /* var errors = ModelState
            .Where(x => x.Value.Errors.Count > 0)
            .Select(x => new
            {
            Property = x.Key,
            Errors = x.Value.Errors.Select(e => e.ErrorMessage).ToList()
             })
            .ToList(); */
            if (ModelState.IsValid)  
            {

                if (employee.Id != id) { return BadRequest("Invalid employee id"); }
                _unitOfWork.EmployeeRepository.Delete(employee);
                var count = await _unitOfWork.CompleteAsync();
                if (count > 0)
                {
                    if(employee.ImageName is not null)
                    {
                        DocumentSettings.DeleteFile("images", employee.ImageName);
                    }


                    return RedirectToAction(nameof(Index));
                }

            }

            return View();
        }

    }
}
