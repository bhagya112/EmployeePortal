using EmployeePortal.Data;
using EmployeePortal.Models;

namespace EmployeePortal.Services 
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly AppDbContext _context;

        public EmployeeRepository(AppDbContext context)
        {
            _context = context;
        }

        public void Add(Employee emp)
        {
            _context.Employees.Add(emp);
            _context.SaveChanges();
        }

        public Employee GetByEmailAndPassword(string email, string password)
        {
            return _context.Employees
                .FirstOrDefault(e => e.Email == email && e.Password == password);
        }

        public List<Employee> GetAll()
        {
            return _context.Employees.ToList();
        }

       
        public Employee GetById(Guid id)
        {
            return _context.Employees.Find(id);
        }

        public void Update(Employee emp)
        {
            _context.Employees.Update(emp);
            _context.SaveChanges();
        }
    }
}