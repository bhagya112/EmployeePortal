using EmployeePortal.Models;

namespace EmployeePortal.Repositories
{
    public interface IMeetingRepository
    {
        void Add(Meeting meeting);
        List<Meeting> GetAll();
    }
}