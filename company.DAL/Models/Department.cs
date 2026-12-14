using System;
using System.Collections.Generic;
using System.Text;

namespace company.DAL.Models
{
    public class Department : BaseEntity
    {
        public int Code { get; set; }
        public string Name { get; set; }

        public DateTime CreatAt { get; set; }

        public List<Employee> ? Employees { get; set; }


    }
}
