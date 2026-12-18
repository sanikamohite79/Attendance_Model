using MySqlConnector;
using AttendanceAPI.DTOs;

namespace AttendanceAPI.Connectors;

public class DatabaseConnector
{
    private readonly string _connectionString;

    public DatabaseConnector(IConfiguration configuration)
    {
        _connectionString =configuration.GetConnectionString("DefaultConnection")
         ?? throw new Exception("Database connection string not found.");
    }

    public async Task<int> SaveAsync(CreateAttendanceSessionRequestDto request)
    {
        await using var connection = new MySqlConnection(_connectionString);
        await connection.OpenAsync();

        // Check duplicate
        string checkQuery = @" SELECT COUNT(*) FROM attendance_sessions WHERE batch_id = @BatchId AND session_date = @SessionDate AND starts_at = @StartTime AND ends_at = @EndTime";
        await using var checkCommand = new MySqlCommand(checkQuery, connection);
        checkCommand.Parameters.AddWithValue("@BatchId", request.BatchId);
        checkCommand.Parameters.AddWithValue("@SessionDate", request.SessionDate.Date);
        checkCommand.Parameters.AddWithValue("@StartTime", request.StartTime);
        checkCommand.Parameters.AddWithValue("@EndTime", request.EndTime);
        int count = Convert.ToInt32(await checkCommand.ExecuteScalarAsync());
        if (count > 0)
            throw new InvalidOperationException("Session already exists.");

        // Insert data
        string insertQuery = @"
            INSERT INTO attendance_sessions
            (batch_id, policy_id, session_date, session_name,
             starts_at, ends_at, grace_period_minutes)
            VALUES
            (@BatchId, @PolicyId, @SessionDate, @SessionName,
             @StartTime, @EndTime, @GracePeriodMinutes)";

        await using var insertCommand = new MySqlCommand(insertQuery, connection);
        insertCommand.Parameters.AddWithValue("@BatchId", request.BatchId);
        insertCommand.Parameters.AddWithValue("@PolicyId", request.PolicyId);
        insertCommand.Parameters.AddWithValue("@SessionDate", request.SessionDate.Date);
        insertCommand.Parameters.AddWithValue("@SessionName", request.SessionName);
        insertCommand.Parameters.AddWithValue("@StartTime", request.StartTime);
        insertCommand.Parameters.AddWithValue("@EndTime", request.EndTime);
        insertCommand.Parameters.AddWithValue("@GracePeriodMinutes", request.GracePeriodMinutes);
        await insertCommand.ExecuteNonQueryAsync();
        return Convert.ToInt32(insertCommand.LastInsertedId);
    }
}