using company.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace company.PLL.Interfaces
{
    public interface IEmployeeRebository : IGenaricRepository<Employee>
    { 
       Task <List<Employee>> GetByNameAsync(string name);

        /*
        IEnumerable<Employee> GetAll(); 
        Employee? GetEmployee(int id);

        int AddEmployee(Employee employee);
        int UpdateEmployee(Employee employee);
        int DeleteEmployee(Employee employee); 
        */
    } 
}
