using AgentSyncConsole.Helpers;
using AgentSyncConsole.Interfaces;
using AgentSyncConsole.Repositories;
using AgentSyncConsole.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
//using Microsoft.Extensions.Hosting;
using Serilog;

namespace AgentSyncConsole;

/// <summary>
/// Composition root. Wires up configuration, logging, HTTP clients, repositories,
/// and services, then runs the Books Invoice Sync — the .NET equivalent of
/// invoking the Catalyst "CatalystToBooksInvoices" function.
/// </summary>
public class Program
{
    public static async Task<int> Main(string[] args)
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
            .AddEnvironmentVariables()
            .Build();
        //Console.WriteLine(configuration.GetDebugView());
        //Log.Logger = new LoggerConfiguration()
        //    .ReadFrom.Configuration(configuration)
        //    .Enrich.FromLogContext()
        //    .WriteTo.Console()
        //    .WriteTo.File("logs/agentsync-.log", rollingInterval: RollingInterval.Day)
        //    .CreateLogger();
        Console.WriteLine("Configuration loaded: {0}", configuration.GetValue<string>("ConnectionStrings:AgentSyncDb"));
        Console.WriteLine("Configuration: {0}", configuration.GetConnectionString("AgentSyncDb"));
        try
        {
            var services = new ServiceCollection();
            ConfigureServices(services, configuration);
            Console.WriteLine("Starting Books invoice sync...");
            Console.WriteLine("Service: {0}", services);
            Console.WriteLine("Configuration: {0}", configuration);
            await using var provider = services.BuildServiceProvider();
            Console.WriteLine("Service provider: {0}", provider);
            var invoiceSync = provider.GetRequiredService<IBooksInvoiceSyncService>();
            Console.WriteLine("Invoice Sync Service: {0}", invoiceSync);
            var summary = await invoiceSync.RunAsync();
            Console.WriteLine("Invoice sync summary: {0}", summary);
            Console.WriteLine("summary invoice created: {0}", string.Join(", ", summary.CreatedInvoices.Select(i => i.InvoiceNumber)));
            
            Log.Information(
                "Books invoice sync finished => status={Status}, created={Created}, updated={Updated}, skipped={Skipped}",
                summary.Status, summary.TotalCreated, summary.TotalUpdated, summary.TotalSkipped);

            return summary.Status == "success" ? 0 : 1;
        }
        catch (Exception ex)
        {
            Log.Fatal(ex, "AgentSyncConsole terminated unexpectedly");
            Console.WriteLine("Invoice failed : {0}", ex);
            return 1;
        }
        finally
        {
            await Log.CloseAndFlushAsync();
        }
    }

    private static void ConfigureServices(ServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton(configuration);
        services.AddLogging(builder => builder.AddSerilog(dispose: true));

        // Infrastructure
        services.AddSingleton<SqlConnectionFactory>();
        services.AddHttpClient("ZohoAccounts");
        services.AddHttpClient<IBooksApiService, BooksApiService>();

        // Repositories
        services.AddScoped<IInvoiceRepository, InvoiceRepository>();
        services.AddScoped<ICustomerRepository, CustomerRepository>();
        services.AddScoped<ILocationMasterRepository, LocationMasterRepository>();
        services.AddScoped<ITaxMasterRepository, TaxMasterRepository>();
        services.AddScoped<IItemMasterRepository, ItemMasterRepository>();
        services.AddScoped<IInvoiceLineItemRepository, InvoiceLineItemRepository>();
        services.AddScoped<IAccessTokenRepository, AccessTokenRepository>();

        // Common / shared services
        services.AddSingleton<IRetryService, RetryService>();
        services.AddScoped<IAccessTokenService, AccessTokenService>();
        services.AddScoped<IGSTService, GSTService>();
        services.AddScoped<IValidationService, ValidationService>();

        // Feature services (one per converted Catalyst function)
        services.AddScoped<IBooksInvoiceSyncService, BooksInvoiceSyncService>();
        services.AddScoped<ICorporateSyncService, CorporateSyncService>();
        Console.WriteLine("Services configured part 2: {0}", services);
    }
}
