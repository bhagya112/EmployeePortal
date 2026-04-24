using EmployeePortal.Models;
using EmployeePortal.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace EmployeePortal.Controllers.Api
{
    
    [Route("api")]
    [ApiController]
    [Authorize] 
    public class PortalApiController : ControllerBase
    {
        private readonly IEmployeeService _employeeService;
        private readonly IDepartmentService _departmentService;
        private readonly IMeetingService _meetingService;
        private readonly IConfiguration _config;

        public PortalApiController(
            IEmployeeService employeeService,
            IDepartmentService departmentService,
            IMeetingService meetingService,
            IConfiguration config)
        {
            _employeeService = employeeService;
            _departmentService = departmentService;
            _meetingService = meetingService;
            _config = config;
        }

       
        [AllowAnonymous] 
        [HttpPost("account/register")]
        public IActionResult Register([FromBody] Employee emp)
        {
            if (ModelState.IsValid)
            {
                _employeeService.Register(emp);
                return Ok(new { message = "Registration successful" });
            }
            return BadRequest(ModelState);
        }

        //loooooooooooooooooogggggggginnnnnnnnnnn
        [AllowAnonymous]
        [HttpPost("account/login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            var user = _employeeService.ValidateUser(request.Email, request.Password);
            if (user != null)
            {
                var token = GenerateJwtToken(user);
                var cookieOptions = new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true, 
                   SameSite = SameSiteMode.None,
                    Expires = DateTime.UtcNow.AddHours(2)
                };

                Response.Cookies.Append("jwtToken", token, cookieOptions);
                return Ok(new { message = "Login successful", userName = user.Name, userId = user.Id });
            }
            return Unauthorized(new { message = "Invalid email or password" });
        }

        [AllowAnonymous]
        [HttpPost("account/logout")]
        public IActionResult Logout()
        {
            Response.Cookies.Delete("jwtToken");
            return Ok(new { message = "Logged out" });
        }

        [AllowAnonymous]
        [HttpGet("account/user-status")]
        public IActionResult GetUserStatus()
        {
            if (User.Identity.IsAuthenticated)
                return Ok(new { isAuthenticated = true, name = User.Identity.Name });

            return Ok(new { isAuthenticated = false });
        }

        
        [HttpGet("departments")]
        public IActionResult GetDepartments() => Ok(_departmentService.GetAllDepartments());

        [HttpPost("departments")]
        public IActionResult AddDepartment([FromBody] DepartmentCreateDto dto)
        {
            var dept = new Department { Name = dto.Name, Description = dto.Description };
            _departmentService.AddDepartment(dept);
            return Ok(new { message = "Department created successfully!" });
        }

        [HttpGet("departments/report")]
        public IActionResult GetReport() => Ok(_departmentService.GetDepartmentReport());


       
        [HttpGet("employees")]
        public IActionResult GetEmployees() => Ok(_employeeService.GetAllEmployees());

        [HttpPost("employees")]
        public IActionResult AddEmployee([FromBody] EmployeeCreateDto dto)
        {
            var emp = new Employee
            {
                Id = Guid.NewGuid(),
                Name = dto.Name,
                Email = dto.Email,
                Password = dto.Password
            };
            _employeeService.Register(emp);
            return StatusCode(201, new { message = "Employee created!", id = emp.Id });
        }

        [HttpPost("employees/allocate")]
        public IActionResult Allocate([FromBody] AllocationRequest request)
        {
            if (request == null) return BadRequest();
            _employeeService.AllocateEmployee(request.EmployeeId, request.DepartmentId);
            return Ok(new { message = "Employee allocated successfully!" });
        }


        
        [HttpGet("meetings")]
        public IActionResult GetAllMeetings() => Ok(_meetingService.GetAllMeetings());

        [HttpPost("meetings")]
        public IActionResult ScheduleMeeting([FromBody] Meeting meeting)
        {
            _meetingService.AddMeeting(meeting);
            return StatusCode(201, new { message = "Meeting scheduled via API!" });
        }


        private string GenerateJwtToken(Employee user)
        {
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Name)
            };
            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(2),
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public class LoginRequest
        {
            public string Email { get; set; }
            public string Password { get; set; }
        }

        public class AllocationRequest
        {
            public Guid EmployeeId { get; set; }
            public int DepartmentId { get; set; }
        }
    }
}