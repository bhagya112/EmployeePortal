using EmployeePortal.Models;
using EmployeePortal.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EmployeePortal.Controllers
{
    [Authorize]
    public class AdminController : Controller
    {
        private readonly IEmployeeService _employeeService;
        private readonly IDepartmentService _departmentService;
        private readonly IMeetingService _meetingService;

        public AdminController(
            IEmployeeService employeeService,
            IDepartmentService departmentService,
            IMeetingService meetingService)
        {
            _employeeService = employeeService;
            _departmentService = departmentService;
            _meetingService = meetingService;
        }

        public IActionResult AddDepartment() => View();

        //[HttpPost]
        //public IActionResult AddDepartment(Department dept)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        _departmentService.AddDepartment(dept);
        //        return RedirectToAction("DepartmentReport");
        //    }
        //    return View(dept);
        //}

        [HttpPost]
        public IActionResult AddDepartmentAjax(Department dept)
        {
            if (ModelState.IsValid)
            {
                _departmentService.AddDepartment(dept);
                return Json(new { success = true, message = "Department added successfully!" });
            }
            return Json(new { success = false, message = "Validation failed." });
        }

        public IActionResult Allocate()
        {
            ViewBag.Employees = new SelectList(_employeeService.GetAllEmployees(), "Id", "Name");
            ViewBag.Departments = new SelectList(_departmentService.GetAllDepartments(), "Id", "Name");
            return View();
        }

        [HttpPost]
        public IActionResult Allocate(Guid employeeId, int departmentId)
        {
            _employeeService.AllocateEmployee(employeeId, departmentId);
            return RedirectToAction("DepartmentReport");
        }

        [HttpPost]
        public IActionResult AllocateAjax(Guid employeeId, int departmentId)
        {
            try
            {
                _employeeService.AllocateEmployee(employeeId, departmentId);
                return Json(new { success = true, message = "Employee allocated successfully!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error: " + ex.Message });
            }
        }

        public IActionResult DepartmentReport()
        {
            var report = _departmentService.GetDepartmentReport();
            return View(report);
        }

        public IActionResult ScheduleMeeting()
        {
            ViewBag.Departments = new SelectList(_departmentService.GetAllDepartments(), "Id", "Name");
            return View();
        }

        [HttpPost]
        public IActionResult ScheduleMeeting(Meeting meeting)
        {
            if (ModelState.IsValid)
            {
                _meetingService.AddMeeting(meeting);
                return RedirectToAction("DepartmentReport");
            }
            ViewBag.Departments = new SelectList(_departmentService.GetAllDepartments(), "Id", "Name");
            return View(meeting);
        }
        [HttpPost]
        public IActionResult ScheduleMeetingAjax(Meeting meeting)
        {
            if (ModelState.IsValid)
            {
                _meetingService.AddMeeting(meeting);
                return Json(new { success = true, message = "Meeting scheduled successfully!" });
            }
            return Json(new { success = false, message = "Please check your input data." });
        }
    }
}