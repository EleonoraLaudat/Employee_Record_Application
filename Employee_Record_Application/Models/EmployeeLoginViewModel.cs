using System.ComponentModel.DataAnnotations;

namespace Employee_Record_Application.Models
{
    public class EmployeeLoginViewModel
    {
        [Required]
        public string FirstName { get; set; }

        [Required]
        public string LastName { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }
    }
}