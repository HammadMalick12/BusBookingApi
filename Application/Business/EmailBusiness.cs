using Application.DTOS.Requests;
using Application.Exceptions;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Entities;
using FluentValidation;
using Microsoft.Extensions.Logging;

namespace Application.Business;

public class EmailBusiness
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IEmailService _emailService;
    private readonly IValidator<SendEmailRequestDto> _emailValidator;
    private readonly ILogger<EmailBusiness> _logger;

    public EmailBusiness(
        IUnitOfWork unitOfWork,
        IEmailService emailService,
        IValidator<SendEmailRequestDto> emailValidator,
        ILogger<EmailBusiness> logger)
    {
        _unitOfWork = unitOfWork;
        _emailService = emailService;
        _emailValidator = emailValidator;
        _logger = logger;
    }

    public async Task<bool> SendConfirmationEmailAsync(SendEmailRequestDto request)
    {
        _logger.LogInformation("=== START EMAIL DISPATCH PROCESS ===");
        _logger.LogInformation("Sending confirmation email for Booking ID: {BookingId} to: {Email}",
            request.BookingId, request.Email);

        // Validate request
        _logger.LogDebug("Validating email request...");
        var validationResult = await _emailValidator.ValidateAsync(request);
        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(e => e.ErrorMessage).ToArray()
                );

            throw new Exceptions.ValidationException(errors);

        }

        _logger.LogDebug("Email request validation passed");

        // Verify booking exists
        _logger.LogDebug("Verifying booking exists...");
        var booking = await _unitOfWork.Bookings.GetByIdAsync(request.BookingId);
        if (booking == null)
        {
            _logger.LogError("Cannot send email - Booking not found with ID: {BookingId}", request.BookingId);
            throw new NotFoundException(nameof(Booking), request.BookingId);
        }
        _logger.LogDebug("Booking verified. Customer: {FirstName} {LastName}", booking.FirstName, booking.LastName);

        // Send email
        var customerName = $"{booking.FirstName} {booking.LastName}";
        _logger.LogDebug("Dispatching email via SMTP service...");

        var emailSent = await _emailService.SendConfirmationEmailAsync(
            request.Email,
            request.BookingId,
            customerName);

        // Log email attempt
        var status = emailSent ? "Sent" : "Failed";
        var emailLog = new EmailLog(request.BookingId, request.Email, status);
        await _unitOfWork.EmailLogs.AddAsync(emailLog);

        _logger.LogInformation("Email dispatch completed - Status: {Status}", status);
        _logger.LogInformation("=== EMAIL DISPATCH PROCESS COMPLETED ===");

        return emailSent;
    }
}