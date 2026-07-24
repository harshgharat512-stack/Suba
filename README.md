# AgentSyncConsole — Catalyst → .NET Conversion

## Important: only one function was actually uploaded

Your message described three Catalyst functions, but **only one zip was attached**:

| Function you described | Zip uploaded? |
|---|---|
| Corporate Sync (`function_...552312_JobCorporates_NoToSQl.zip`) | ❌ Not uploaded |
| Access Token Management (`function_...023939_accessToken.zip`) | ❌ Not uploaded |
| Zoho Books Invoice Synchronization (`function_...085008_CatalystToBooksInvoices.zip`) | ✅ Uploaded — converted below |

So this solution currently contains a **complete, business-logic-preserving conversion of the Books Invoice Sync function only**. `CorporateSyncService` is a placeholder that logs a warning and does nothing — I did not invent logic for it. `AccessTokenService` **is** fully implemented, but only its *read* path (load latest token by application) came from your source; the *refresh* path was not present in `CatalystToBooksInvoices/index.js` (that function only ever reads the latest row), so I implemented a standard Zoho OAuth refresh-token grant call against `accounts.<region>` to satisfy the "refresh + save" responsibilities you asked for. Please verify that against the real `accessToken` function once you upload it — I'll reconcile any differences.

Upload the other two zips and I'll slot `CorporateSyncService` (and any access-token nuances) into this same solution with the same fidelity.

## What was converted

`function_40815000000085008_CatalystToBooksInvoices/index.js` (788 lines) → `Services/BooksInvoiceSyncService.cs`, with supporting services/repositories. Every STEP comment in the original (STEP 1 through STEP 11, plus the pre-flight block) has a matching, identically-ordered block in the C# code — nothing was simplified, reordered, or dropped:

- STEP 1–3: InvoiceID / Owner_Type(GUEST skip) / Hotel_ID validation
- STEP 4: Customer lookup + the hardcoded fallback Books contact ID (`3233228000000450010`, now in `appsettings.json` → `Sync:HardcodedFallbackCustomerBooksId`)
- STEP 5: Location_Master lookup + failure handling
- STEP 6: GST vs IGST determination (`GSTService`)
- STEP 7/7a: Line item + Item_Master + Tax_Master resolution, including the exact-rate → 5% fallback → hard-error chain, and the "Hotel Charges" default line item when none exist
- STEP 8: Payload construction
- Pre-flight: Customer + per-line-item existence validation against Books (`ValidationService`)
- STEP 9: Stale `BooksInvoiceID` detection (codes 1002/1004) and clearing
- STEP 10: POST vs PUT selection and the Books API call, including the 1002 diagnostic log
- STEP 11: Invoice row update + created/updated/skipped bucketing
- Per-invoice `try/catch` → failed status + logged error, matching the original catch block
- Final summary object, matching `totalCreated/totalUpdated/totalSkipped/...`

## Solution layout

```
AgentSyncConsole.sln
AgentSyncConsole/
  Program.cs                  composition root / DI wiring
  appsettings.json
  Models/                     Invoice, Customer, LocationMaster, TaxMaster, ItemMaster,
                               InvoiceLineItem, AccessTokenRecord, Books API DTOs, sync summary
  Interfaces/                 one interface per service + repository
  Services/
    AccessTokenService.cs     load/validate/refresh/save token — the ONLY token-handling service
    BooksApiService.cs        all HTTP calls to Zoho Books v3
    ValidationService.cs      customer/item pre-flight checks
    GSTService.cs             GST/IGST determination + Tax_Master resolution
    RetryService.cs           shared retry/backoff wrapper
    BooksInvoiceSyncService.cs   the converted function itself
    CorporateSyncService.cs   placeholder — awaiting source upload
  Repositories/                Dapper/SQL Server implementations, one per table
  Helpers/                     SqlConnectionFactory, JsonHelper, DateHelper
  Utilities/Constants.cs       status strings, GST types, Books API codes
```

## Persistence layer note

The Catalyst function used `zcql`/datastore tables (`Invoice`, `Customer`, `Location_Master`, `Tax_Master`, `Item_Master`, `Invoice_LineItem`, `accesToken`). This solution assumes those become SQL Server tables with **identical column names** (locked schema from the source comments), accessed via Dapper. If your actual AgentSyncConsole database uses different table/column names, tell me and I'll adjust the repositories only — the service logic won't need to change.

## Build

Open `AgentSyncConsole.sln` in Visual Studio (or `dotnet build` from the `AgentSyncConsole/` folder) — .NET 8, NuGet-restored on first build. Fill in `ConnectionStrings:AgentSyncDb` and `ZohoAuth:ClientId/ClientSecret/RefreshToken` in `appsettings.json` (or user secrets / environment variables) before running.

I could not run `dotnet build` in this sandbox (no .NET SDK installed here), so this hasn't been compiled — please build it on your end and send me any compiler errors and I'll fix them immediately.
