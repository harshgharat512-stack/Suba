using AgentSyncConsole.Models;

namespace AgentSyncConsole.Interfaces;

public interface IAccessTokenRepository
{
    Task<AccessTokenRecord?> GetLatestAsync(string application, CancellationToken ct = default);
    Task SaveAsync(AccessTokenRecord token, CancellationToken ct = default);
}
