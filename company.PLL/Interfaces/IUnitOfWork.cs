using System;
using System.Collections.Generic;
using System.Text;

namespace company.PLL.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IDepartmentRepository DepartmentRepository { get; }
        IEmployeeRebository EmployeeRepository   { get;  }

        int Complete();


    }
}
