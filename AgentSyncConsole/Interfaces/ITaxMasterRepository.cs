using AgentSyncConsole.Models;

namespace AgentSyncConsole.Interfaces;

public interface ITaxMasterRepository
{
    Task<TaxMaster?> FindByTypeAndRateAsync(string gstType, string rate, CancellationToken ct = default);
}
