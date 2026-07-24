using AgentSyncConsole.Interfaces;
using Microsoft.Extensions.Logging;

namespace AgentSyncConsole.Services;

/// <summary>
/// Placeholder for the "Corporate Sync" Catalyst function
/// (function_40815000000552312_JobCorporates_NoToSQl.zip). That function's
/// source code was NOT included in this upload batch — only
/// CatalystToBooksInvoices.zip was provided — so this cannot yet be converted
/// 1:1 without inventing business logic. Upload that function's zip and this
/// class will be filled in with the same fidelity as BooksInvoiceSyncService:
/// pagination, batch processing, validation, address/GST mapping, duplicate
/// checking, SQL updates, logging, and execution summary, preserved exactly.
/// </summary>
public class CorporateSyncService : ICorporateSyncService
{
    private readonly ILogger<CorporateSyncService> _logger;

    public CorporateSyncService(ILogger<CorporateSyncService> logger)
    {
        _logger = logger;
    }

    public Task RunAsync(CancellationToken ct = default)
    {
        _logger.LogWarning(
            "CorporateSyncService is a placeholder — the source for function_40815000000552312_JobCorporates_NoToSQl.zip " +
            "was not part of this upload, so its business logic has not been converted yet.");
        return Task.CompletedTask;
    }
}
