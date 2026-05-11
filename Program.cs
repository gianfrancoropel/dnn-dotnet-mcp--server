using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using Connect.DNN.Powershell.Data;
using Connect.DNN.Powershell.Framework;
using DnnApiServer.Services;
using DnnApiServer.Tools;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ModelContextProtocol.Server;
using Serilog;

var builder = Host.CreateApplicationBuilder(args);

// Configure logging
builder.Logging.AddConsole(consoleLogOptions =>
{
    // Configure all logs to go to stderr
    consoleLogOptions.LogToStandardErrorThreshold = LogLevel.Trace;
});

// builder.Logging.AddFile(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TestServer.log"));

// Add configurations
builder.Configuration.AddEnvironmentVariables();

// Attempt to load sites.json if DNN_SITES_FILE is specified
Config config = LoadConfiguration(builder.Configuration);


// Register services
builder.Services.AddSingleton(config);


// Configure HttpClient
builder.Services.AddHttpClient();
builder.Services.AddSingleton<DnnService>();

// Add MCP server with tools from assembly
builder.Services
    .AddMcpServer()
    .WithStdioServerTransport()
    .WithToolsFromAssembly();

// Add Services to the service collection
builder.Services.AddSingleton<DnnService>();
builder.Services.AddSingleton<ModuleService>();
builder.Services.AddSingleton<PortalService>();
builder.Services.AddSingleton<PageService>();
builder.Services.AddSingleton<RoleService>();
builder.Services.AddSingleton<UserService>();
builder.Services.AddSingleton<HostService>();
builder.Services.AddSingleton<OpenContentService>();
builder.Services.AddSingleton<PersonaBarApiService>();

// Build and run
await builder.Build().RunAsync();





// Helper function to load configuration
static Config LoadConfiguration(IConfiguration configuration)
{
    var config = new Config
    {
        ApiUrl = configuration["DNN_API_URL"] ?? string.Empty,
        Username = configuration["DNN_USERNAME"] ?? string.Empty,
        Password = configuration["DNN_PASSWORD"] ?? string.Empty
    };

    var sitesPath = /*configuration["DNN_SITES_FILE"] ||*/ "c:/sacha/dnn/Dnn-Powershell/Connect.DNN.Powershell/bin/Debug/sites.json";
    if (!string.IsNullOrEmpty(sitesPath) && File.Exists(sitesPath))
    {
        try
        {
            var fileContent = File.ReadAllText(sitesPath);
            var sitesConfig = JsonSerializer.Deserialize<SitesConfig>(fileContent);
            var siteName = configuration["DNN_SITE"] ?? "dnn18"; // Default to dnn18 if not specified

            if (sitesConfig?.Sites != null && sitesConfig.Sites.TryGetValue(siteName, out var site))
            {
                if (!string.IsNullOrEmpty(site.Expires) && DateTime.TryParse(site.Expires, out var expirationDate))
                {
                    if (expirationDate > DateTime.Now)
                    {
                        config.ApiUrl = site.Url;
                        config.Token = site.Token;
                        config.TokenExpiration = expirationDate;
                        Console.Error.WriteLine($"Loaded configuration for site {siteName} from {sitesPath}");
                    }
                    else
                    {
                        Console.Error.WriteLine($"Token for site {siteName} has expired");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error loading {sitesPath}: {ex.Message}");
        }
    }

    // Validate configuration
    if (string.IsNullOrEmpty(config.ApiUrl))
    {
        throw new Exception("DNN_API_URL environment variable is required if not using a site configuration file");
    }

    if (string.IsNullOrEmpty(config.Token))
    {
        if (string.IsNullOrEmpty(config.Username))
        {
            throw new Exception("DNN_USERNAME environment variable is required if not using a token");
        }

        if (string.IsNullOrEmpty(config.Password))
        {
            throw new Exception("DNN_PASSWORD environment variable is required if not using a token");
        }
    }

    return config;
}

// SitesConfig model
class SitesConfig
{
    [JsonPropertyName("sites")]
    public Dictionary<string, SiteConfig>? Sites { get; set; }
}

class SiteConfig
{
    [JsonPropertyName("url")]
    public string Url { get; set; } = string.Empty;
    [JsonPropertyName("token")]
    public string Token { get; set; } = string.Empty;

    [JsonPropertyName("expires")]
    public string Expires { get; set; } = string.Empty;
}
