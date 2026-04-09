using Application.Interfaces.Services;
using Application.Interfaces.Repositories;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Services;

public class PricingService : IPricingService
{
    private readonly ITripRepository _tripRepository;
    private readonly ILogger<PricingService> _logger;
    private const decimal BaseRatePerMile = 0.75m;
    private const decimal SmallSuitcasePrice = 5.00m;
    private const decimal LargeSuitcasePrice = 10.00m;
    private const int DiscountThreshold = 4;
    private const decimal GroupDiscountRate = 0.10m;

    public PricingService(ITripRepository tripRepository, ILogger<PricingService> logger)
    {
        _tripRepository = tripRepository;
        _logger = logger;
    }

    public async Task<decimal> CalculateBasePriceAsync(string fromCity, string toCity, int passengers)
    {
        _logger.LogDebug("Calculating base price for route: {FromCity} -> {ToCity}, Passengers: {Passengers}",
            fromCity, toCity, passengers);

        var trip = await _tripRepository.GetByRouteAsync(fromCity, toCity);
        if (trip == null)
        {
            _logger.LogError("Cannot calculate price - Route not found: {FromCity} -> {ToCity}", fromCity, toCity);
            throw new InvalidOperationException($"No route found from {fromCity} to {toCity}");
        }

        var basePrice = trip.Distance * BaseRatePerMile * passengers;
        _logger.LogDebug("Base price calculated: ${BasePrice} (Distance: {Distance} miles * Rate: ${Rate})",
            basePrice, trip.Distance, BaseRatePerMile);

        return basePrice;
    }

    public decimal CalculateSuitcasePrice(int smallSuitcases, int largeSuitcases)
    {
        var total = (smallSuitcases * SmallSuitcasePrice) + (largeSuitcases * LargeSuitcasePrice);
        _logger.LogDebug("Suitcase price calculated: ${Total} (Small: {Small} * ${SmallPrice}, Large: {Large} * ${LargePrice})",
            total, smallSuitcases, SmallSuitcasePrice, largeSuitcases, LargeSuitcasePrice);
        return total;
    }

    public decimal ApplyDiscounts(decimal totalPrice, int passengers, DateTime travelDate)
    {
        var discountedPrice = totalPrice;
        _logger.LogDebug("Applying discounts to price: ${OriginalPrice}", totalPrice);

        // Group discount for 4+ passengers
        if (passengers >= DiscountThreshold)
        {
            var discountAmount = discountedPrice * GroupDiscountRate;
            discountedPrice -= discountAmount;
            _logger.LogDebug("Group discount applied ({Passengers}+ passengers): -${DiscountAmount}",
                DiscountThreshold, discountAmount);
        }

        // Early booking discount (7+ days in advance)
        if (travelDate.Date >= DateTime.UtcNow.Date.AddDays(7))
        {
            var discountAmount = discountedPrice * 0.05m;
            discountedPrice -= discountAmount;
            _logger.LogDebug("Early booking discount applied (7+ days advance): -${DiscountAmount}", discountAmount);
        }

        var finalPrice = Math.Round(discountedPrice, 2);
        _logger.LogDebug("Final price after discounts: ${FinalPrice}", finalPrice);

        return finalPrice;
    }
}
