namespace AgentSyncConsole.Utilities;

/// <summary>
/// Values that were hardcoded/literal constants in the original Catalyst
/// function body (index.js). Kept centralized instead of scattered so a
/// future change only needs to happen in one place.
/// </summary>
public static class Constants
{
    public const string BooksStatusPending = "pending";
    public const string BooksStatusProcessed = "processed";
    public const string BooksStatusFailed = "failed";
    public const string BooksStatusSkipped = "skipped";

    public const string OwnerTypeGuest = "GUEST";

    public const string GstTypeGst = "GST";
    public const string GstTypeIgst = "IGST";

    public const int BooksCodeSuccess = 0;
    public const int BooksCodeResourceNotFound = 1002;
    public const int BooksCodeInvalidId = 1004;

    public const string DefaultUnit = "nos";
    public const string DefaultLineItemName = "Hotel Charges";
    public const string DefaultLineItemDescription = "Room Invoice";

    /// <summary>
    /// Only invoices whose Invoice_Number starts with this prefix are Tax
    /// Invoices and should be processed. Proforma Invoices ("PI 61349") do
    /// not start with this prefix and are skipped.
    /// </summary>
    public const string TaxInvoiceFolioPrefix = "INVC";
}