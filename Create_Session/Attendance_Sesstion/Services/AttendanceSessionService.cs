using AttendanceAPI.DTOs;
using AttendanceAPI.Models;
using AttendanceAPI.Repositories;

namespace AttendanceAPI.Services;

public class AttendanceSessionService
{
    private readonly AttendanceSessionRepository _repository;

    public AttendanceSessionService(
        AttendanceSessionRepository repository)
    {
        _repository = repository;
    }

    public AttendanceSessionResponseDto CreateSession(
        CreateAttendanceSessionDto dto)
    {
        if (dto.BatchId <= 0)
            throw new ArgumentException("Invalid Batch ID.");

        if (dto.PolicyId <= 0)
            throw new ArgumentException("Invalid Policy ID.");

        if (string.IsNullOrWhiteSpace(dto.SessionName))
            throw new ArgumentException("Session name is required.");

        if (dto.SessionDate == default ||
            dto.StartTime == default ||
            dto.EndTime == default)
            throw new ArgumentException("Date and time are required.");

        if (dto.EndTime <= dto.StartTime)
            throw new ArgumentException("End time must be greater than start time.");

        if (dto.GracePeriodMinutes < 0)
            throw new ArgumentException("Invalid grace period.");

        var session = new AttendanceSession
        {
            BatchId = dto.BatchId,
            PolicyId = dto.PolicyId,
            SessionDate = dto.SessionDate,
            SessionName = dto.SessionName,
            StartTime = dto.StartTime,
            EndTime = dto.EndTime,
            GracePeriodMinutes = dto.GracePeriodMinutes
        };

        if (_repository.Exists(session))
            throw new InvalidOperationException("Session already exists.");

        _repository.Add(session);

        return new AttendanceSessionResponseDto
        {
            Id = session.Id,
            BatchId = session.BatchId,
            PolicyId = session.PolicyId,
            SessionDate = session.SessionDate,
            SessionName = session.SessionName,
            StartTime = session.StartTime,
            EndTime = session.EndTime,
            GracePeriodMinutes = session.GracePeriodMinutes
        };
    }

    public List<AttendanceSessionResponseDto> GetAllSessions()
    {
        return _repository.GetAll().Select(session =>
            new AttendanceSessionResponseDto
            {
                Id = session.Id,
                BatchId = session.BatchId,
                PolicyId = session.PolicyId,
                SessionDate = session.SessionDate,
                SessionName = session.SessionName,
                StartTime = session.StartTime,
                EndTime = session.EndTime,
                GracePeriodMinutes = session.GracePeriodMinutes
            }).ToList();
    }
}