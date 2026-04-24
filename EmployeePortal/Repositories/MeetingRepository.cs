using EmployeePortal.Data;
using EmployeePortal.Models;

namespace EmployeePortal.Repositories
{
    public class MeetingRepository : IMeetingRepository
    {
        private readonly AppDbContext _context;
        public MeetingRepository(AppDbContext context) => _context = context;

        public void Add(Meeting meeting)
        {
            _context.Meetings.Add(meeting);
            _context.SaveChanges();
        }

        public List<Meeting> GetAll() => _context.Meetings.ToList();
    }
}