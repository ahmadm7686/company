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
        public int Add(T model)
        {
            _Context.Set<T>().Add(model);
            return _Context.SaveChanges();
        }

        public int Delete(T model)
        {
            _Context.Set<T>().Remove(model);
            return _Context.SaveChanges();
        }

        public T? Get(int id)
        {
            if (typeof(T) == typeof(Employee))
            {
                return _Context.Employees.Include(E => E.Department).FirstOrDefault(E => E.Id == id) as T;
            }
            return _Context.Set<T>().Find(id);
        }

        public IEnumerable<T> GetAll()
        {
            if(typeof(T) == typeof(Employee))
            {
                return (IEnumerable <T>) _Context.Employees.Include(E=>E.Department).ToList();
            }
            return _Context.Set<T>().ToList();
        }

        public int Update(T model)
        {
            _Context.Set<T>().Update(model);
            return _Context.SaveChanges();
        }
    }
}
