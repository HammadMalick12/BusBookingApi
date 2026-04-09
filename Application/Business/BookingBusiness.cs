using Application.DTOS.Requests;
using Application.DTOS.Responses;
using Application.Exceptions;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using AutoMapper;
using Domain.Entities;
using Domain.Enums;
using FluentValidation;
using Microsoft.Extensions.Logging;

namespace Application.Business;

public class BookingBusiness
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly IPricingService _pricingService;
    private readonly IValidator<CreateBookingRequestDto> _createBookingValidator;
    private readonly ILogger<BookingBusiness> _logger;

    public BookingBusiness(
        IUnitOfWork unitOfWork,
        IMapper mapper,
        IPricingService pricingService,
        IValidator<CreateBookingRequestDto> createBookingValidator,
        ILogger<BookingBusiness> logger)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _pricingService = pricingService;
        _createBookingValidator = createBookingValidator;
        _logger = logger;
    }

    public async Task<BookingResponseDto> CreateBookingAsync(
        string fromCity,
        string toCity,
        DateTime travelDate,
        DateTime? returnDate,
        int passengers,
        string tripType,
        string preferredTime,
        CreateBookingRequestDto customerDetails)
    {
        _logger.LogInformation("=== START BOOKING CREATION PROCESS ===");
        _logger.LogInformation("Creating booking for customer: {FirstName} {LastName}, Email: {Email}",
            customerDetails.FirstName, customerDetails.LastName, customerDetails.Email);
        _logger.LogInformation("Trip Details - From: {FromCity}, To: {ToCity}, Date: {TravelDate}, Passengers: {Passengers}, Type: {TripType}",
            fromCity, toCity, travelDate.ToString("yyyy-MM-dd"), passengers, tripType);

        // Validate customer details
        _logger.LogDebug("Validating customer booking request...");
        var validationResult = await _createBookingValidator.ValidateAsync(customerDetails);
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

        _logger.LogDebug("Customer details validation passed");

        // Get trip details
        _logger.LogDebug("Fetching trip information for route: {FromCity} to {ToCity}", fromCity, toCity);
        var trip = await _unitOfWork.Trips.GetByRouteAsync(fromCity, toCity);
        if (trip == null)
        {
            _logger.LogError("Trip route not found: {FromCity} to {ToCity}", fromCity, toCity);
            throw new NotFoundException(nameof(Trip), $"{fromCity}-{toCity}");
        }
        _logger.LogDebug("Trip found - Distance: {Distance} km", trip.Distance);

        // REMOVED ALL PRICE CALCULATION CODE

        // Create booking entity WITHOUT totalPrice
        var booking = new Booking(
            fromCity,
            toCity,
            travelDate,
            returnDate,
            passengers,
            Enum.Parse<TripType>(tripType, true),
            customerDetails.FirstName,
            customerDetails.LastName,
            customerDetails.Telephone,
            customerDetails.Email,
            customerDetails.SmallSuitcases,
            customerDetails.LargeSuitcases,
            customerDetails.AdditionalInformation);  // REMOVED totalPrice

        _logger.LogDebug("Booking entity created with ID: {BookingId}", booking.Id);

        // Save to database
        _logger.LogDebug("Persisting booking to database...");
        await _unitOfWork.BeginTransactionAsync();
        try
        {
            var bookingId = await _unitOfWork.Bookings.AddAsync(booking);
            await _unitOfWork.CommitTransactionAsync();

            _logger.LogInformation("Booking successfully saved with ID: {BookingId}", bookingId);

            var response = _mapper.Map<BookingResponseDto>(booking);
            _logger.LogInformation("=== BOOKING CREATION COMPLETED SUCCESSFULLY ===");

            return response;
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackTransactionAsync();
            _logger.LogError(ex, "Failed to save booking. Transaction rolled back. Error: {ErrorMessage}", ex.Message);
            throw;
        }
    }

    public async Task<BookingResponseDto> GetBookingByIdAsync(Guid id)
    {
        _logger.LogInformation("Retrieving booking with ID: {BookingId}", id);

        var booking = await _unitOfWork.Bookings.GetByIdAsync(id);
        if (booking == null)
        {
            _logger.LogWarning("Booking not found with ID: {BookingId}", id);
            throw new NotFoundException(nameof(Booking), id);
        }

        _logger.LogDebug("Booking retrieved successfully. Customer: {FirstName} {LastName}",
            booking.FirstName, booking.LastName);

        return _mapper.Map<BookingResponseDto>(booking);
    }
}