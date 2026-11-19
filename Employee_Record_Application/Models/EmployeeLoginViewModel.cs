using System.ComponentModel.DataAnnotations;

namespace Employee_Record_Application.Models
{
    public class EmployeeLoginViewModel
    {
        [Required]
        public int EmployeeId { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }
    }
}