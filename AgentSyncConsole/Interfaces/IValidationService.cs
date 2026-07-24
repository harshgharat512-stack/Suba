using AgentSyncConsole.Models;

namespace AgentSyncConsole.Interfaces;

/// <summary>Pre-flight resource validation against Zoho Books (customer / item existence checks).</summary>
public interface IValidationService
{
    //Task<ResourceValidationResult> ValidateCustomerAsync(string accessToken, string customerId, CancellationToken ct = default);
    //Task<ResourceValidationResult> ValidateItemAsync(string accessToken, string itemId, CancellationToken ct = default);
}
