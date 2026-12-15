using System;
using System.Collections.Generic;
using System.Text;

namespace company.PLL.Interfaces
{
    public interface IUnitOfWork : IAsyncDisposable
    {
        IDepartmentRepository DepartmentRepository { get; }
        IEmployeeRebository EmployeeRepository   { get;  }

        Task<int> CompleteAsync();


    }
}
