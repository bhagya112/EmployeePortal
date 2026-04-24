using EmployeePortal.Models;
using EmployeePortal.Repositories;

public class DepartmentService : IDepartmentService
{
    private readonly IDepartmentRepository _repo;

    public DepartmentService(IDepartmentRepository repo)
    {
        _repo = repo;
    }

    public void AddDepartment(Department dept) => _repo.Add(dept);

    public List<Department> GetAllDepartments() => _repo.GetAll();

    public List<Department> GetDepartmentReport() => _repo.GetDepartmentsWithDetails();
}