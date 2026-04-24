using EmployeePortal.Models;
using EmployeePortal.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeePortal.Controllers
{
    //[Route("api/[controller]")]
    //[ApiController]
    //[Authorize] // Requires the JWT cookie we setup earlier
    //public class AdminApiController : ControllerBase
    //{
    //    private readonly IEmployeeService _employeeService;
    //    private readonly IDepartmentService _departmentService;
    //    private readonly IMeetingService _meetingService;

    //    public AdminApiController(IEmployeeService emp, IDepartmentService dept, IMeetingService meet)
    //    {
    //        _employeeService = emp;
    //        _departmentService = dept;
    //        _meetingService = meet;
    //    }

    //    [HttpGet("report")]
    //    public IActionResult GetReport() => Ok(_departmentService.GetDepartmentReport());

    //    [HttpGet("departments")]
    //    public IActionResult GetDepartments() => Ok(_departmentService.GetAllDepartments());

    //    [HttpGet("employees")]
    //    public IActionResult GetEmployees() => Ok(_employeeService.GetAllEmployees());

    //    [HttpPost("add-department")]
    //    public IActionResult AddDepartment([FromBody] Department dept)
    //    {
    //        _departmentService.AddDepartment(dept);
    //        return Ok(new { message = "Department added successfully" });
    //    }

    //    [HttpPost("allocate")]
    //    public IActionResult Allocate([FromBody] AllocateRequest req)
    //    {
    //        _employeeService.AllocateEmployee(req.EmployeeId, req.DepartmentId);
    //        return Ok(new { message = "Allocated successfully" });
    //    }

    //    [HttpPost("schedule-meeting")]
    //    public IActionResult ScheduleMeeting([FromBody] Meeting meeting)
    //    {
    //        _meetingService.AddMeeting(meeting);
    //        return Ok(new { message = "Meeting scheduled" });
    //    }
    //}

    //public class AllocateRequest
    //{
    //    public Guid EmployeeId { get; set; }
    //    public int DepartmentId { get; set; }
    //}
}
    