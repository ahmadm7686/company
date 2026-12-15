using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace company.PL.Dtos
{
    public class CreateEmployeeDto
    {
        [Required(ErrorMessage = "Name is required")]
        public string Name { get; set; }

        [Range(22, 50, ErrorMessage = "Age must be between 22 and 50")]
        public int? Age { get; set; }

        [DataType(DataType.EmailAddress, ErrorMessage = "Please enter a valid email address")]
        public string Email { get; set; }

        [Phone]
        public string Phone { get; set; }
        
        public string Address { get; set; }

        
        [DataType(DataType.Currency, ErrorMessage = "Please enter a valid salary")]
        public decimal Salary { get; set; }

        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }
        [DisplayName("Hiring Date")]
        public DateTime HiringDate { get; set; }
        [DisplayName("Created At")]
        public DateTime CreatAt { get; set; }


        [DisplayName("Department")]
        public int? DepartmentId { get; set; }
        public string? ImageName { get; set; }

        public IFormFile? Image { get; set; }


    }
}
