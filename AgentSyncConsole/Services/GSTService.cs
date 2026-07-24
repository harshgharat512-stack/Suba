using AgentSyncConsole.Interfaces;
using AgentSyncConsole.Utilities;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace AgentSyncConsole.Services;

/// <summary>
/// Converted from STEP 6 (GST TYPE) and the Tax_Master lookup block (STEP 7a) of index.js.
/// Rule, verbatim from the original:
///   1. Read Customer.Place_Of_Supply
///   2. Read Location_Master.stateCode
///   3. If equal => GST
///   4. If not equal => IGST
///   5. If Customer.Place_Of_Supply is blank => throw error (enforced by caller before this is invoked)
/// Tax_ID resolution: exact (gstType, Rate) match, then fallback to Rate = 5, then hard error.
/// </summary>
public class GSTService : IGSTService
{
    private readonly ITaxMasterRepository _taxMasterRepository;
    private readonly string _fallbackRate;
    private readonly ILogger<GSTService> _logger;

    public GSTService(ITaxMasterRepository taxMasterRepository, IConfiguration configuration, ILogger<GSTService> logger)
    {
        _taxMasterRepository = taxMasterRepository;
        _fallbackRate = configuration.GetValue<string?>("Sync:DefaultTaxRateFallback");
        _logger = logger;
    }

    public string DetermineGstType(string customerStateCode, string locationStateCode)
    {
        var gstType = string.Equals(customerStateCode, locationStateCode, StringComparison.OrdinalIgnoreCase)
            ? Constants.GstTypeGst
            : Constants.GstTypeIgst;

        _logger.LogInformation(
            "GST DETERMINATION => {{customerPlaceOfSupply: {CustomerStateCode}, locationStateCode: {LocationStateCode}, gstTypeSelected: {GstType}}}",
            customerStateCode, locationStateCode, gstType);

        return gstType;
    }

    public async Task<string> ResolveTaxIdAsync(string gstType, string taxRate, CancellationToken ct = default)
    {
        _logger.LogInformation("TAX LOOKUP INPUT => gstType={GstType}, rawTaxRate={TaxRate}", gstType, taxRate);

        var exact = await _taxMasterRepository.FindByTypeAndRateAsync(gstType, taxRate, ct);
        var taxId = exact?.GST_ID?.Trim();

        if (string.IsNullOrEmpty(taxId))
        {
            _logger.LogInformation("TAX MASTER FALLBACK => no exact match for Rate={TaxRate}, trying Rate={FallbackRate}", taxRate, _fallbackRate);
            var fallback = await _taxMasterRepository.FindByTypeAndRateAsync(gstType, _fallbackRate, ct);
            taxId = fallback?.GST_ID?.Trim();
        }

        if (string.IsNullOrEmpty(taxId))
        {
            throw new InvalidOperationException($"No GST_ID found in Tax_Master for GST_Type={gstType}");
        }

        _logger.LogInformation("GST_ID SELECTED => gstType={GstType}, taxRate={TaxRate}, selectedGST_ID={TaxId}", gstType, taxRate, taxId);
        return taxId;
    }
}
