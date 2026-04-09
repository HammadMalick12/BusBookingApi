using Dapper;
using Domain.Entities;
using Application.Interfaces.Repositories;
using Infrastructure.Data;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Repositories;

public class EmailLogRepository : IEmailLogRepository
{
    private readonly MySqlContext _context;
    private readonly ILogger<EmailLogRepository> _logger;

    public EmailLogRepository(MySqlContext context, ILogger<EmailLogRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task AddAsync(EmailLog emailLog)
    {
        _logger.LogDebug("Logging email dispatch - Booking ID: {BookingId}, Status: {Status}",
            emailLog.BookingId, emailLog.Status);

        const string sql = @"
            INSERT INTO email_logs (id, booking_id, email, sent_at, status)
            VALUES (@Id, @BookingId, @Email, @SentAt, @Status)";

        using var connection = _context.CreateConnection();
        await connection.ExecuteAsync(sql, new
        {
            Id = emailLog.Id.ToString(),
            BookingId = emailLog.BookingId.ToString(),
            emailLog.Email,
            emailLog.SentAt,
            emailLog.Status
        });

        _logger.LogDebug("Email log entry created with ID: {LogId}", emailLog.Id);
    }
}
