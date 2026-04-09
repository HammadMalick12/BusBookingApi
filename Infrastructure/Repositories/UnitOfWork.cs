using System.Data;
using Application.Interfaces.Repositories;
using Infrastructure.Data;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly MySqlContext _context;
    private IDbTransaction? _transaction;
    private readonly ILogger<UnitOfWork> _logger;

    public IBookingRepository Bookings { get; }
    public ITripRepository Trips { get; }
    public IEmailLogRepository EmailLogs { get; }

    public UnitOfWork(
        MySqlContext context,
        IBookingRepository bookingRepository,
        ITripRepository tripRepository,
        IEmailLogRepository emailLogRepository,
        ILogger<UnitOfWork> logger)
    {
        _context = context;
        Bookings = bookingRepository;
        Trips = tripRepository;
        EmailLogs = emailLogRepository;
        _logger = logger;
    }

    public async Task BeginTransactionAsync()
    {
        _logger.LogDebug("Beginning database transaction");
        var connection = _context.CreateConnection();
        if (connection.State != ConnectionState.Open)
            connection.Open();

        _transaction = connection.BeginTransaction();
        _logger.LogDebug("Transaction started");
    }

    public async Task CommitTransactionAsync()
    {
        _logger.LogDebug("Committing database transaction");
        _transaction?.Commit();
        _transaction?.Dispose();
        _transaction = null;
        _logger.LogDebug("Transaction committed successfully");
    }

    public async Task RollbackTransactionAsync()
    {
        _logger.LogDebug("Rolling back database transaction");
        _transaction?.Rollback();
        _transaction?.Dispose();
        _transaction = null;
        _logger.LogDebug("Transaction rolled back");
    }

    public void Dispose()
    {
        _transaction?.Dispose();
    }
}
