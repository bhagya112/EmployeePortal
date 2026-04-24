using EmployeePortal.Models;
using EmployeePortal.Repositories;
using EmployeePortal.Services;

public class MeetingService : IMeetingService
{
    private readonly IMeetingRepository _repo;

    public MeetingService(IMeetingRepository repo)
    {
        _repo = repo;
    }

    public void AddMeeting(Meeting meeting)
    {
        // Business logic: Ensure UTC for PostgreSQL
        meeting.ScheduledTime = DateTime.SpecifyKind(meeting.ScheduledTime, DateTimeKind.Utc);
        _repo.Add(meeting);
    }

    public List<Meeting> GetAllMeetings() => _repo.GetAll();
}