using AgentSyncConsole.Models;

namespace AgentSyncConsole.Interfaces;

public interface IInvoiceRepository
{
    Task<IReadOnlyList<Invoice>> GetAllRowsAsync(CancellationToken ct = default);
    Task UpdateRowAsync(Invoice invoice, CancellationToken ct = default);
}
