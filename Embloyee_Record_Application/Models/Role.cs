namespace Embloyee_Record_Application.Models
{
    public class Role
    {

        public int RoleID { get; set; }

        public string RoleName { get; set; }    

        public ICollection<Employee> Employees { get; set; } //Collection Navigation property
    }
    }
}
