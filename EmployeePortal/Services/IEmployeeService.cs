using EmployeePortal.Models;

public interface IEmployeeService
{
    void Register(Employee emp);
    Employee ValidateUser(string email, string password);
    List<Employee> GetAllEmployees();
    void AllocateEmployee(Guid employeeId, int departmentId);
}