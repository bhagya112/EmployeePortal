using Microsoft.AspNetCore.Mvc;

namespace EmployeePortal.Controllers
{
   
    [ApiExplorerSettings(IgnoreApi = true)] 
    public class AccountController : Controller
    {
        [HttpGet]
        public IActionResult Login()
        {
            return View(); 
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View(); 
        }
    }
}