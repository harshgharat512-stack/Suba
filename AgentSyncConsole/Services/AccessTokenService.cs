using System.Text.Json;
using AgentSyncConsole.Interfaces;
using AgentSyncConsole.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace AgentSyncConsole.Services;

/// <summary>
/// Centralized authentication logic — the ONLY place in the solution that loads,
/// validates, refreshes, or saves an OAuth token. Every other service must call
/// GetValidAccessTokenAsync() rather than touching the accesToken table directly.
///
/// The token *read* path (latest row by application, ordered by CREATEDTIME desc)
/// is converted 1:1 from index.js's zcql query in the Books invoice function.
/// The refresh-token grant call itself was not part of the uploaded
/// CatalystToBooksInvoices function (that function only ever reads the latest
/// row); it is implemented here against the standard Zoho OAuth token endpoint
/// so the service fulfils the "refresh + save" responsibilities requested for
/// the (not yet uploaded) accessToken Catalyst function. Replace/verify against
/// that function's real source once it is uploaded.
/// </summary>
public class AccessTokenService : IAccessTokenService
{
    private readonly IAccessTokenRepository _repository;
    private readonly HttpClient _http;
    private readonly IConfiguration _configuration;
    private readonly ILogger<AccessTokenService> _logger;
    private readonly int _skewSeconds;

    public AccessTokenService(
        IAccessTokenRepository repository,
        IHttpClientFactory httpClientFactory,
        IConfiguration configuration,
        ILogger<AccessTokenService> logger)
    {
        _repository = repository;
        _http = httpClientFactory.CreateClient("ZohoAccounts");
        _configuration = configuration;
        _logger = logger;
        _skewSeconds = configuration.GetValue<int?>("ZohoAuth:TokenRefreshSkewSeconds") ?? 120;
    }

    public async Task<AccessTokenRecord?> LoadLatestTokenAsync(string application, CancellationToken ct = default)
    {
        var token = await _repository.GetLatestAsync(application, ct);
        //var token = "1000.32d71002d795315bddd966102870c34b.d63978d751eafddd40221be54f7ceb55";
        Console.WriteLine($"Token: {token}");
        if (token is null)
        {
            _logger.LogError("No {Application} access token found", application);
            return null;
        }

        _logger.LogInformation("Token loaded => tokenROWID={RowId}, tokenCreatedTime={CreatedTime}", token.ROWID, token.CREATEDTIME);
        return token;
    }

    public bool IsExpired(AccessTokenRecord token)
    {
        if (token.expiresAt is null) return true;
        return token.expiresAt.Value <= DateTime.UtcNow.AddSeconds(_skewSeconds);
    }

    public async Task<string> GetValidAccessTokenAsync(string application, CancellationToken ct = default)
    {
        var token = await LoadLatestTokenAsync(application, ct)
            ?? throw new InvalidOperationException($"No {application} access token found");

        if (IsExpired(token))
        {
            _logger.LogInformation("{Application} token expired or expiring soon — refreshing", application);
            token = await RefreshAsync(token, ct);
        }

        var accessToken = (token.accessToken ?? string.Empty).Trim();

        if (string.IsNullOrEmpty(accessToken))
        {
            throw new InvalidOperationException($"No {application} access token found");
        }

        return accessToken;
    }

    public async Task<AccessTokenRecord> RefreshAsync(AccessTokenRecord currentToken, CancellationToken ct = default)
    {
        var accountsHost = _configuration["ZohoAuth:AccountsHost"] ?? "accounts.zoho.in";
        var clientId = _configuration["ZohoAuth:ClientId"];
        var clientSecret = _configuration["ZohoAuth:ClientSecret"];
        var refreshToken = currentToken.refreshToken ?? _configuration["ZohoAuth:RefreshToken"];

        if (string.IsNullOrEmpty(clientId) || string.IsNullOrEmpty(clientSecret) || string.IsNullOrEmpty(refreshToken))
        {
            throw new InvalidOperationException(
                "Cannot refresh token: ZohoAuth:ClientId / ClientSecret / RefreshToken are not configured.");
        }

        var requestUri = $"https://{accountsHost}/oauth/v2/token" +
                          $"?refresh_token={Uri.EscapeDataString(refreshToken)}" +
                          $"&client_id={Uri.EscapeDataString(clientId)}" +
                          $"&client_secret={Uri.EscapeDataString(clientSecret)}" +
                          $"&grant_type=refresh_token";

        using var response = await _http.PostAsync(requestUri, content: null, ct);
        var body = await response.Content.ReadAsStringAsync(ct);

        using var doc = JsonDocument.Parse(body);
        var root = doc.RootElement;

        if (!root.TryGetProperty("access_token", out var accessTokenElement))
        {
            _logger.LogError("Token refresh failed => {Body}", body);
            throw new InvalidOperationException($"Token refresh failed: {body}");
        }

        var expiresInSeconds = root.TryGetProperty("expires_in", out var expiresElement) ? expiresElement.GetInt32() : 3600;

        var updated = new AccessTokenRecord
        {
            ROWID = currentToken.ROWID,
            application = currentToken.application,
            accessToken = accessTokenElement.GetString(),
            refreshToken = refreshToken,
            expiresAt = DateTime.UtcNow.AddSeconds(expiresInSeconds),
            CREATEDTIME = currentToken.CREATEDTIME
        };

        await _repository.SaveAsync(updated, ct);
        _logger.LogInformation("Token refreshed and saved => tokenROWID={RowId}", updated.ROWID);

        return updated;
    }
}
