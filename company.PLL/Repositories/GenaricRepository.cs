using company.DAL.Data.Contexts;
using company.DAL.Models;
using company.PLL.Interfaces;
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
            return _Context.Set<T>().Find(id);
        }

        public IEnumerable<T> GetAll()
        {
            return _Context.Set<T>().ToList();
        }

        public int Update(T model)
        {
            _Context.Set<T>().Update(model);
            return _Context.SaveChanges();
        }
    }
}
