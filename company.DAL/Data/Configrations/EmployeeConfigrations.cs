using company.DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace company.DAL.Data.Configrations
{
    public class EmployeeConfigrations : IEntityTypeConfiguration<Employee>
    {
        public void Configure(EntityTypeBuilder<Employee> builder)
        {
            builder.Property(e => e.Salary).HasColumnType("decimal(18,2)");

            builder.HasOne(e => e.Department) // nav employee to department
                   .WithMany(d => d.Employees) // nav department to employee
                   .HasForeignKey(e => e.DepartmentId) // foreign key in employee table
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
