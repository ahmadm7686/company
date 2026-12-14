using company.DAL.Data.Contexts;
using company.PLL.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace company.PLL.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {

        public readonly CompanyDbContext _context;
        public IDepartmentRepository DepartmentRepository { get; } //null

        public IEmployeeRebository EmployeeRepository { get; } //null

        
        public UnitOfWork(CompanyDbContext context)

        {
            _context = context;
            DepartmentRepository = new DepartmentRopository(_context);
            EmployeeRepository = new EmployeeRebository(_context);
        }

        public int Complete()
        {
            return _context.SaveChanges();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
