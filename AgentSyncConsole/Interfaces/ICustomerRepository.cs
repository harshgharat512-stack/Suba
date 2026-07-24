using AgentSyncConsole.Models;

namespace AgentSyncConsole.Interfaces;

public interface ICustomerRepository
{
    Task<Customer?> FindByCustomerIdAsync(string customerId, CancellationToken ct = default);
}
