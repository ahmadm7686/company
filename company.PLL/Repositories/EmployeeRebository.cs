using company.DAL.Data.Contexts;
using company.DAL.Models;
using company.PLL.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace company.PLL.Repositories
{
    public class EmployeeRebository : GenaricRepository<Employee>, IEmployeeRebository
    {

        public readonly CompanyDbContext _context;

        public EmployeeRebository(CompanyDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<List<Employee>> GetByNameAsync(string name)
        {
            return await _context.Employees.Include(e => e.Department).Where(e => e.Name.ToLower().Contains(name.ToLower())).ToListAsync();
                
        }

        /*
        public readonly CompanyDbContext _context;

        public EmployeeRebository(CompanyDbContext context)
         {
             _context = context;
         }
         public int AddEmployee(Employee employee)
         {
             _context.Employees.Add(employee);
             return _context.SaveChanges();
         }

         public int DeleteEmployee(Employee employee)
         {
             _context.Employees.Remove(employee);
             return _context.SaveChanges();
         }               


         public IEnumerable<Employee> GetAll()
         {
             return _context.Employees.ToList();
         }

         public Employee? GetEmployee(int id)
         {
             return _context.Employees.Find(id);
         }

         public int UpdateEmployee(Employee employee)
         {
             _context.Employees.Update(employee);
             return _context.SaveChanges();
         }
         */
    }
}
