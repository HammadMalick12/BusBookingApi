using Dapper;
using Domain.Entities;
using Application.Interfaces.Repositories;
using Infrastructure.Data;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Repositories;

public class TripRepository : ITripRepository
{
    private readonly MySqlContext _context;
    private readonly ILogger<TripRepository> _logger;

    public TripRepository(MySqlContext context, ILogger<TripRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Trip?> GetByRouteAsync(string fromCity, string toCity)
    {
        _logger.LogDebug("Fetching trip route: {FromCity} -> {ToCity}", fromCity, toCity);

        const string sql = @"
            SELECT 
                id as Id,
                from_city as FromCity,
                to_city as ToCity,
                distance as Distance
            FROM trips 
            WHERE from_city = @FromCity AND to_city = @ToCity";

        using var connection = _context.CreateConnection();
        var trip = await connection.QuerySingleOrDefaultAsync<Trip>(sql,
            new { FromCity = fromCity, ToCity = toCity });

        if (trip == null)
            _logger.LogDebug("No route found: {FromCity} -> {ToCity}", fromCity, toCity);
        else
            _logger.LogDebug("Route found - Distance: {Distance} km", trip.Distance);

        return trip;
    }
}
