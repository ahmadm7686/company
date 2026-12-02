using System.ComponentModel.DataAnnotations;

namespace company.PL.Dtos
{
    public class CreatDepartmentDto
    {
        [Required (ErrorMessage ="Name is required")]
        public string Name { get; set; }

        [Required (ErrorMessage ="Code is required")]
        public  int Code { get; set; }

        [Required(ErrorMessage = "date of creation is required")]
        public DateTime CreatAt { get; set; }

    }
}
