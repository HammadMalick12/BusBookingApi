using Dapper;
using Domain.Entities;
using Application.Interfaces.Repositories;
using Infrastructure.Data;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Repositories;

public class BookingRepository : IBookingRepository
{
    private readonly MySqlContext _context;
    private readonly ILogger<BookingRepository> _logger;

    public BookingRepository(MySqlContext context, ILogger<BookingRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Booking?> GetByIdAsync(Guid id)
    {
        _logger.LogDebug("Fetching booking with ID: {BookingId}", id);

        const string sql = @"
            SELECT 
                id as Id,
                from_city as FromCity,
                to_city as ToCity,
                travel_date as TravelDate,
                return_date as ReturnDate,
                passengers as Passengers,
                trip_type as TripType,
                first_name as FirstName,
                last_name as LastName,
                telephone as Telephone,
                email as Email,
                small_suitcases as SmallSuitcases,
                large_suitcases as LargeSuitcases,
                additional_information as AdditionalInformation,
                created_at as CreatedAt
            FROM bookings 
            WHERE id = @Id";

        using var connection = _context.CreateConnection();
        var booking = await connection.QuerySingleOrDefaultAsync<Booking>(sql, new { Id = id.ToString() });

        if (booking == null)
            _logger.LogDebug("No booking found with ID: {BookingId}", id);
        else
            _logger.LogDebug("Booking retrieved successfully with ID: {BookingId}", id);

        return booking;
    }

    public async Task<Guid> AddAsync(Booking booking)
    {
        _logger.LogDebug("Inserting new booking with ID: {BookingId}", booking.Id);

        const string sql = @"
            INSERT INTO bookings (
                id, from_city, to_city, travel_date, return_date, 
                passengers, trip_type, first_name, last_name, telephone, 
                email, small_suitcases, large_suitcases, additional_information, 
                created_at)
            VALUES (
                @Id, @FromCity, @ToCity, @TravelDate, @ReturnDate, 
                @Passengers, @TripType, @FirstName, @LastName, @Telephone, 
                @Email, @SmallSuitcases, @LargeSuitcases, @AdditionalInformation, 
                @CreatedAt)";

        using var connection = _context.CreateConnection();
        await connection.ExecuteAsync(sql, new
        {
            Id = booking.Id.ToString(),
            booking.FromCity,
            booking.ToCity,
            booking.TravelDate,
            booking.ReturnDate,
            booking.Passengers,
            TripType = (int)booking.TripType,
            booking.FirstName,
            booking.LastName,
            booking.Telephone,
            booking.Email,
            booking.SmallSuitcases,
            booking.LargeSuitcases,
            booking.AdditionalInformation,
            //booking.TotalPrice,
            booking.CreatedAt
        });

        _logger.LogDebug("Booking inserted successfully with ID: {BookingId}", booking.Id);
        return booking.Id;
    }

    public async Task<bool> ExistsAsync(Guid id)
    {
        const string sql = "SELECT COUNT(1) FROM bookings WHERE id = @Id";

        using var connection = _context.CreateConnection();
        var count = await connection.ExecuteScalarAsync<int>(sql, new { Id = id.ToString() });
        return count > 0;
    }
}

