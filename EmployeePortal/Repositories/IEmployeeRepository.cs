using EmployeePortal.Models;

public interface IEmployeeRepository
{
    void Add(Employee emp);
    Employee GetByEmailAndPassword(string email, string password);
    List<Employee> GetAll();
    Employee GetById(Guid id);
    void Update(Employee emp);
}