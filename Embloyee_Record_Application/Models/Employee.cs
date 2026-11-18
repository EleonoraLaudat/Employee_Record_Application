using System.ComponentModel.DataAnnotations.Schema;

namespace Embloyee_Record_Application.Models
{
    public class Employee
    {

        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string Gender { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
        public string Position { get; set; }
        public decimal Salary { get; set; }

        // One-to-Many relationship with Role

        [ForeignKey("Role")]
        public int DepartmentID { get; set; }
        public Role Role { get; set; }; //Reference navigation property
    }
}
