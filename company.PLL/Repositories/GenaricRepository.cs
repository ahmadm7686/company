using company.DAL.Data.Contexts;
using company.DAL.Models;
using company.PLL.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace company.PLL.Repositories
{
    public class GenaricRepository<T> : IGenaricRepository<T> where T : BaseEntity
    {

        public readonly CompanyDbContext _Context;
        public GenaricRepository(CompanyDbContext context)
        {
            _Context = context;
        }

        public async Task<IEnumerable<T>> GetAllAsync()
        {
            if (typeof(T) == typeof(Employee))
            {
                return (IEnumerable<T>)await _Context.Employees.Include(E => E.Department).ToListAsync();
            }
            return await _Context.Set<T>().ToListAsync();
        }

        public async Task<T?> GetAsync(int id)
        {
            if (typeof(T) == typeof(Employee))
            {
                return await _Context.Employees.Include(E => E.Department).FirstOrDefaultAsync(E => E.Id == id) as T;
            }
            return await _Context.Set<T>().FindAsync(id);
        }




        public async Task AddAsync(T model)
        {
            await _Context.Set<T>().AddAsync(model);
            
        }


        public void Update(T model)
        {
            _Context.Set<T>().Update(model);

        }


        public void Delete(T model)
        {
            _Context.Set<T>().Remove(model);
            
        }

        

      
       
    }
}
