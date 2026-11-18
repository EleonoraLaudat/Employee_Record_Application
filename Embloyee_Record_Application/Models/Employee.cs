namespace Embloyee_Record_Application.Models
{
    public class Employee
    {

        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
        public string Position { get; set; }
        public decimal Salary { get; set; }
        public bool isAdmin { get; set; } = false;
    }
}
