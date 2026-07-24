using AgentSyncConsole.Models;

namespace AgentSyncConsole.Interfaces;

public interface ILocationMasterRepository
{
    Task<LocationMaster?> FindByHotelIdAsync(string hotelId, CancellationToken ct = default);
}
