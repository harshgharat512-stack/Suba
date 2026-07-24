using AgentSyncConsole.Helpers;
using AgentSyncConsole.Interfaces;
using AgentSyncConsole.Models;
using Dapper;

namespace AgentSyncConsole.Repositories;

/// <summary>Equivalent of: SELECT CustomerID, booksID, Place_of_Supply FROM Customer WHERE CustomerID = ? LIMIT 1</summary>
public class CustomerRepository : ICustomerRepository
{
    private readonly SqlConnectionFactory _factory;

    public CustomerRepository(SqlConnectionFactory factory) => _factory = factory;

    public async Task<Customer?> FindByCustomerIdAsync(string customerId, CancellationToken ct = default)
    {
        using var conn = await _factory.CreateOpenConnectionAsync(ct);
        const string sql = @"SELECT TOP 1 CustomerID, booksID, Place_Of_Supply
                              FROM Customer
                              WHERE CustomerID = @CustomerID";
        Console.WriteLine($"Executing SQL: {sql} with CustomerID: {customerId}");
        return await conn.QuerySingleOrDefaultAsync<Customer>(
            new CommandDefinition(sql, new { CustomerID = customerId }, cancellationToken: ct));
    }
}
