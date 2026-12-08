using System.ComponentModel.DataAnnotations;

namespace Employee_Record_Application.Models
{
    public class EmployeeCreateViewModel : EmployeeEditViewModel
    {
        [Required]
        [MinLength(8)]
        [DataType(DataType.Password)]
        public string Password { get; set; } = "";

        [Display(Name = "Background Check Cleared")]
        public bool BackgroundCheckClear { get; set; }
    }
}