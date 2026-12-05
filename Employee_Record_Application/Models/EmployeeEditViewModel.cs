using System.ComponentModel.DataAnnotations;

namespace Employee_Record_Application.Models
{
    public class EmployeeEditViewModel
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "First Name")]
        public string FirstName { get; set; } = "";

        [Required]
        [Display(Name = "Last Name")]
        public string LastName { get; set; } = "";

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Date of Birth")]
        public DateTime DateOfBirth { get; set; }

        [Required]
        public string Gender { get; set; } = "";

        [Required]
        [EmailAddress]
        public string Email { get; set; } = "";

        [Required]
        [Display(Name = "Phone Number")]
        public string PhoneNumber { get; set; } = "";

        [Required]
        public string Address { get; set; } = "";

        [Required]
        public string Position { get; set; } = "";

        [Range(0, 10000000)]
        public decimal Salary { get; set; }
    }
}