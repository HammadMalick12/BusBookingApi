using Application.Business;
using Application.DTOS.Requests;
using Application.DTOS.Responses;
using Application.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using MySql.Data.MySqlClient;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class BookingsController : ControllerBase
{
    private readonly BookingBusiness _bookingBusiness;
    private readonly ILogger<BookingsController> _logger;

    public BookingsController(BookingBusiness bookingBusiness, ILogger<BookingsController> logger)
    {
        _bookingBusiness = bookingBusiness;
        _logger = logger;
    }

    [HttpPost]
    [ProducesResponseType(typeof(BookingResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CreateBooking(
        [FromQuery] string fromCity,
        [FromQuery] string toCity,
        [FromQuery] DateTime travelDate,
        [FromQuery] DateTime? returnDate,
        [FromQuery] int passengers,
        [FromQuery] string tripType,
        [FromQuery] string preferredTime,
        [FromBody] CreateBookingRequestDto request)
    {
        _logger.LogInformation("API Request: POST /api/bookings - Creating new booking");

        var response = await _bookingBusiness.CreateBookingAsync(
            fromCity, toCity, travelDate, returnDate, passengers, tripType, preferredTime, request);

        _logger.LogInformation("API Response: Booking created successfully with ID: {BookingId}", response.Id);

        return CreatedAtAction(nameof(GetBooking), new { id = response.Id }, response);
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(BookingResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetBooking(Guid id)
    {
        _logger.LogInformation("API Request: GET /api/bookings/{BookingId} - Retrieving booking", id);

        var response = await _bookingBusiness.GetBookingByIdAsync(id);

        _logger.LogInformation("API Response: Booking retrieved successfully");

        return Ok(response);
    }
    [HttpGet("test-db")]
    public async Task<IActionResult> TestDatabase()
    {
        try
        {
            using var connection = new MySqlConnection("Server=localhost;Database=busbookingsystem;User=root;Password=mD147@9875;Port=3306;");
            connection.Open();
            return Ok("Connection successful!");
        }
        catch (Exception ex)
        {
            return BadRequest($"Connection failed: {ex.Message}");
        }
    }
}
