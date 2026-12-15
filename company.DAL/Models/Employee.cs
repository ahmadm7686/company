using System;
using System.Collections.Generic;
using System.Text;

namespace company.DAL.Models
{
    public class Employee : BaseEntity
    { 
        public string Name { get; set; }
        public int? Age { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public decimal Salary { get; set; }
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime HiringDate { get; set; }
        public DateTime CreatAt { get; set; }
        // remember that 
        public int? DepartmentId { get; set; }
        public Department? Department { get; set; }

        public string? ImageName { get; set; }





    }
}
