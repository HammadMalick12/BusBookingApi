using Application.Business;
using Application.DTOS.Requests;
using Application.DTOS.Requests;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class EmailController : ControllerBase
{
    private readonly EmailBusiness _emailBusiness;
    private readonly ILogger<EmailController> _logger;

    public EmailController(EmailBusiness emailBusiness, ILogger<EmailController> logger)
    {
        _emailBusiness = emailBusiness;
        _logger = logger;
    }

    [HttpPost("confirmation")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> SendConfirmation([FromBody] SendEmailRequestDto request)
    {
        _logger.LogInformation("API Request: POST /api/email/confirmation - Sending confirmation email");

        var result = await _emailBusiness.SendConfirmationEmailAsync(request);

        _logger.LogInformation("API Response: Email sent successfully");

        return Ok(new
        {
            success = result,
            message = result ? "Confirmation email sent successfully" : "Failed to send confirmation email",
            bookingId = request.BookingId,
            email = request.Email
        });
    }
}
