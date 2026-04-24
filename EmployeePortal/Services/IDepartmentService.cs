using EmployeePortal.Models;

public interface IDepartmentService
{
    void AddDepartment(Department dept);
    List<Department> GetDepartmentReport();
    List<Department> GetAllDepartments();
}