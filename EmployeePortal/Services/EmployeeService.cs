using EmployeePortal.Models;

public class EmployeeService : IEmployeeService
{
    private readonly IEmployeeRepository _repo;

    public EmployeeService(IEmployeeRepository repo)
    {
        _repo = repo;
    }

    public void Register(Employee emp)
    {
        _repo.Add(emp);
    }

    public Employee ValidateUser(string email, string password)
    {
        return _repo.GetByEmailAndPassword(email, password);
    }

    public List<Employee> GetAllEmployees()
    {
        return _repo.GetAll();
    }

    public void AllocateEmployee(Guid employeeId, int departmentId)
    {
        var emp = _repo.GetById(employeeId);
        if (emp != null)
        {
            emp.DepartmentId = departmentId;
            _repo.Update(emp);
        }
    }
}
//using EmployeePortal.Data;
//using EmployeePortal.Models;

//public class EmployeeService : IEmployeeService
//{
//    private readonly AppDbContext _context;

//    public EmployeeService(AppDbContext context)
//    {
//        _context = context;
//    }

//    public void Register(Employee emp)
//    {
//        _context.Employees.Add(emp);
//        _context.SaveChanges();
//    }

//    public Employee ValidateUser(string email, string password)
//    {
//        return _context.Employees
//            .FirstOrDefault(e => e.Email == email && e.Password == password);
//    }

//    public List<Employee> GetAllEmployees()
//    {
//        return _context.Employees.ToList();
//    }

//    public void AllocateEmployee(int employeeId, int departmentId)
//    {
//        var emp = _context.Employees.Find(employeeId);
//        if (emp != null)
//        {
//            emp.DepartmentId = departmentId;
//            _context.SaveChanges();
//        }
//    }
//}