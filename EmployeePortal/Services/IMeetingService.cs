using EmployeePortal.Models;

namespace EmployeePortal.Services
{
    public interface IMeetingService
    {
        void AddMeeting(Meeting meeting);
        List<Meeting> GetAllMeetings();
    }
}
