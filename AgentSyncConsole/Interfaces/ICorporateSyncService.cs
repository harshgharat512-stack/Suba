namespace AgentSyncConsole.Interfaces;

/// <summary>
/// Placeholder contract for the Corporate Sync Catalyst function
/// (function_40815000000552312_JobCorporates_NoToSQl.zip). That function's
/// source was not included in this upload batch, so implementation is pending;
/// this interface reserves its place in the solution per the requested
/// architecture (read, paginate, batch, validate, map address/GST, dedupe, SQL update, log, summarize).
/// </summary>
public interface ICorporateSyncService
{
    Task RunAsync(CancellationToken ct = default);
}
