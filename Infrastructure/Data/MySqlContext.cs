using System.Data;
using MySql.Data.MySqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Data;

public class MySqlContext
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<MySqlContext> _logger;
    private readonly string _connectionString;

    public MySqlContext(IConfiguration configuration, ILogger<MySqlContext> logger)
    {
        _configuration = configuration;
        _logger = logger;
        _connectionString = _configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
    }

    public IDbConnection CreateConnection()
    {
        _logger.LogDebug("Creating MySQL database connection");
        return new MySqlConnection(_connectionString);
    }
}
