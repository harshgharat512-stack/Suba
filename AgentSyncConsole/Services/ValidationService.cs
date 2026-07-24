using AgentSyncConsole.Interfaces;
using AgentSyncConsole.Models;
using Microsoft.Extensions.Logging;

namespace AgentSyncConsole.Services;

/// <summary>
/// Converted from validateCustomer() and validateItem() in index.js.
/// Same success condition (code === 0 and the resource node is present)
/// and same failure payload shape (resourceType, resourceID, booksCode, reason).
/// </summary>
public class ValidationService : IValidationService
{
    private readonly IBooksApiService _booksApi;
    private readonly ILogger<ValidationService> _logger;

    public ValidationService(IBooksApiService booksApi, ILogger<ValidationService> logger)
    {
        _booksApi = booksApi;
        _logger = logger;
    }

    //public async Task<ResourceValidationResult> ValidateCustomerAsync(string accessToken, string customerId, CancellationToken ct = default)
    //{
    //    var resp = await _booksApi.GetContactAsync(accessToken, customerId, ct);
    //    _logger.LogInformation("CUSTOMER VALIDATION => {Response}", resp.RawBody);

    //    if (resp.Code == 0 && resp.Contact is not null)
    //    {
    //        return new ResourceValidationResult { Valid = true };
    //    }

    //    return new ResourceValidationResult
    //    {
    //        Valid = false,
    //        ResourceType = "Customer",
    //        ResourceID = customerId,
    //        BooksCode = resp.Code,
    //        Reason = resp.Message ?? "Resource does not exist in Books organization"
    //    };
    //}

    //public async Task<ResourceValidationResult> ValidateItemAsync(string accessToken, string itemId, CancellationToken ct = default)
    //{
    //    var resp = await _booksApi.GetItemAsync(accessToken, itemId, ct);
    //    _logger.LogInformation("ITEM VALIDATION => {Response}", resp.RawBody);

    //    if (resp.Code == 0 && resp.Item is not null)
    //    {
    //        return new ResourceValidationResult { Valid = true };
    //    }

    //    return new ResourceValidationResult
    //    {
    //        Valid = false,
    //        ResourceType = "Item",
    //        ResourceID = itemId,
    //        BooksCode = resp.Code,
    //        Reason = resp.Message ?? "Resource does not exist in Books organization"
    //    };
    //}
}
