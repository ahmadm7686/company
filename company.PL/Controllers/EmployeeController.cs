using company.DAL.Models;
using company.PL.Dtos;
using company.PLL.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace company.PL.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly IEmployeeRebository _employeeRepository;

        public EmployeeController(IEmployeeRebository employeeRepository)
        {
            _employeeRepository = employeeRepository;
        }

        [HttpGet]
        public IActionResult Index()
        {

            var employees = _employeeRepository.GetAll();

            return View(employees);

        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(CreateEmployeeDto Model)
        {
            if (ModelState.IsValid)
            {
                var Employee = new Employee()
                {
                    Name = Model.Name,
                    Age = Model.Age,
                    Email = Model.Email,
                    Phone = Model.Phone,
                    Address = Model.Address,
                    Salary = Model.Salary,
                    IsActive = Model.IsActive,
                    IsDeleted = Model.IsDeleted,
                    HiringDate = Model.HiringDate,
                    CreatAt = Model.CreatAt
                };

                int count = _employeeRepository.Add(Employee);

                if (count > 0)
                {
                    return RedirectToAction(nameof(Index));
                }

            }

            return View();
        }

        [HttpGet]
        public IActionResult Details(int? id, string viewName = "Details")
        {
            if (id == null) { return BadRequest("invalid id"); }
 
            var Employee = _employeeRepository.Get(id.Value);

            if (Employee == null) { return NotFound(new { StatusCode = 404, Message = $"Employee with Id {id} is not found" }); }

            return View(viewName, Employee);

        }
        [HttpGet]
        public IActionResult Edit(int? id)
        {
            
            if (id == null) { return BadRequest("invalid id"); }

            var Employee = _employeeRepository.Get(id.Value);
            if (Employee == null) { return BadRequest(new { statusCode = 404, message = $"Employee with Id {id} is not found" }); }

            var EmployeeDto = new CreateEmployeeDto()
            {
                Name = Employee.Name,
                Age = Employee.Age,
                Email = Employee.Email,
                Phone = Employee.Phone,
                Address = Employee.Address,
                Salary = Employee.Salary,
                IsActive = Employee.IsActive,
                IsDeleted = Employee.IsDeleted,
                HiringDate = Employee.HiringDate,
                CreatAt = Employee.CreatAt
            };

            return View(EmployeeDto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit([FromRoute] int id, CreateEmployeeDto Model)
        {
            if (ModelState.IsValid)
            {
                // if (Model.Id != id) { return BadRequest("Invalid employee id"); }
                var Employee = new Employee()
                {
                    Id = id,
                    Name = Model.Name,
                    Age = Model.Age,
                    Email = Model.Email,
                    Phone = Model.Phone,
                    Address = Model.Address,
                    Salary = Model.Salary,
                    IsActive = Model.IsActive,
                    IsDeleted = Model.IsDeleted,
                    HiringDate = Model.HiringDate,
                    CreatAt = Model.CreatAt
                };


                var count = _employeeRepository.Update(Employee);
                if (count > 0)
                {
                    return RedirectToAction(nameof(Index));

                }
            }
            return View(Model);

        }


        [HttpGet]
        public IActionResult Delete(int? id)
        {
            /*
            if (id == null) { return BadRequest("Invalid id"); }

            var department = _departmentRepository.Get(id.Value);
            if (department == null) { return NotFound("Department not found"); }

           */
            return Details(id, "Delete");

        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete([FromRoute] int id, Employee employee)
        {
            if (ModelState.IsValid)
            {

                if (employee.Id != id) { return BadRequest("Invalid employee id"); }
                int count = _employeeRepository.Delete(employee);
                if (count > 0)
                {
                    return RedirectToAction(nameof(Index));
                }

            }

            return View();
        }

    }
}
