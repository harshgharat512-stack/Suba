using AgentSyncConsole.Models;

namespace AgentSyncConsole.Interfaces;

public interface IInvoiceLineItemRepository
{
    Task<IReadOnlyList<InvoiceLineItem>> GetByInvoiceIdAsync(string invoiceId, CancellationToken ct = default);
}
