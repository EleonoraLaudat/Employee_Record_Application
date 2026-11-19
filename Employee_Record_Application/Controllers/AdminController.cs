using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Employee_Record_Application.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
      
       
    }
}
