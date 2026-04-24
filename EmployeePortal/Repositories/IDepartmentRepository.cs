using EmployeePortal.Models;

namespace EmployeePortal.Repositories
{
    public interface IDepartmentRepository
    {
        void Add(Department dept);
        List<Department> GetAll();
        List<Department> GetDepartmentsWithDetails(); 
    }
}