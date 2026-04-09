using System;

namespace Domain.Entities;

public class EmailLog
{
    public Guid Id { get; private set; }
    public Guid BookingId { get; private set; }  // This property was MISSING
    public string Email { get; private set; }
    public DateTime SentAt { get; private set; }
    public string Status { get; private set; }

    private EmailLog() { }

    public EmailLog(Guid bookingId, string email, string status)
    {
        Id = Guid.NewGuid();
        BookingId = bookingId;  // Now this works!
        Email = email;
        SentAt = DateTime.UtcNow;
        Status = status;
    }
}