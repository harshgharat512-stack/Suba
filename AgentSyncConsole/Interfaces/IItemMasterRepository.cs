using AgentSyncConsole.Models;

namespace AgentSyncConsole.Interfaces;

public interface IItemMasterRepository
{
    Task<ItemMaster?> FindByProductNameAsync(string productName, CancellationToken ct = default);
}
