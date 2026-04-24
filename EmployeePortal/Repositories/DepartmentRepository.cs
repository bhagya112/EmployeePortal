using EmployeePortal.Data;
using EmployeePortal.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeePortal.Repositories
{
    public class DepartmentRepository : IDepartmentRepository
    {
        private readonly AppDbContext _context;
        public DepartmentRepository(AppDbContext context) => _context = context;

        public void Add(Department dept)
        {
            _context.Departments.Add(dept);
            _context.SaveChanges();
        }

        public List<Department> GetAll() => _context.Departments.ToList();

        public List<Department> GetDepartmentsWithDetails()
        {
            return _context.Departments
                .Include(d => d.Employees)
                .Include(d => d.Meetings)
                .ToList();
        }
    }
}