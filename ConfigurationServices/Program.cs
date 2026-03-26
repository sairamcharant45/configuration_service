using ConfigurationServices.Core.Domain.Models;
using ConfigurationServices.Core.Domain.Repositories;
using ConfigurationServices.Core.Domain.Services;
using ConfigurationServices.Core.Persistence.Repositories;
using ConfigurationServices.Core.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using NLog;
using NLog.Web;
using VaultSharp;
using VaultSharp.V1.AuthMethods.Token;
using VaultSharp.V1.Commons;

var logger = NLog.LogManager.Setup().LoadConfigurationFromAppSettings().GetCurrentClassLogger();
logger.Info("Init main");

var builder = WebApplication.CreateBuilder(args);

await ConfigureServices(builder);

builder.Host.UseNLog();

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

// For Proxy Servers
string basePath = builder.Configuration["BasePath"];
if (!string.IsNullOrEmpty(basePath))
{
    app.Use(async (context, next) =>
    {
        context.Request.PathBase = basePath;
        await next.Invoke();
    });
}

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseForwardedHeaders();
}
else
{
    app.UseExceptionHandler("/Error");
    app.UseStatusCodePagesWithReExecute("/Error/{0}");
    app.UseForwardedHeaders();
}


app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.RunAsync();

async Task ConfigureServices(WebApplicationBuilder builder)
{
    builder.Services.Configure<ForwardedHeadersOptions>(options =>
    {
        options.ForwardedHeaders =
            ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
        // Only loopback proxies are allowed by default.
        // Clear that restriction because forwarders are enabled by explicit 
        // configuration.
        options.KnownNetworks.Clear();
        options.KnownProxies.Clear();
    });
    var environment = builder.Environment;
    // Load secrets from Vault only in Staging or Production
    if (environment.IsStaging() || environment.IsProduction())
    {
        var vaultAddress = builder.Configuration["Vault:Address"];
        var vaultToken = builder.Configuration["Vault:Token"];
        var secretPath = builder.Configuration["Vault:SecretPath"];

        // Initialize Vault client
        var authMethod = new TokenAuthMethodInfo(vaultToken);
        var vaultClientSettings = new VaultClientSettings(vaultAddress, authMethod);
        var vaultClient = new VaultClient(vaultClientSettings);

        // Fetch secret data from Vault
        Secret<SecretData> secret = await vaultClient.V1.Secrets.KeyValue.V2.ReadSecretAsync(
            path: secretPath,
            mountPoint: "secret"
        );

        var data = secret.Data.Data;

        // Override configuration values
        var memoryConfig = new Dictionary<string, string?>
        {
            ["ConnectionStrings:ConfigurationsConnString"] = data["ConnectionStrings:ConfigurationsConnString"]?.ToString()
        };

        // Inject Vault secrets into configuration
        builder.Configuration.AddInMemoryCollection(memoryConfig);
    }
    else
    {
        Console.WriteLine("Skipping Vault secrets loading (Development environment).");
    }
    var configurationConnectionString = builder.Configuration.GetConnectionString("ConfigurationsConnString");


    builder.Services.AddRouting(options => options.LowercaseUrls = true);
    builder.Services.AddAntiforgery(options => options.HeaderName = "XSRF-TOKEN");

    builder.Services.AddScoped<Microsoft.Extensions.Logging.ILogger, Microsoft.Extensions.Logging.Logger<UnitOfWork>>();
    builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
    builder.Services.AddScoped<IMobileAppConfigurationService,MobileAppConfigurationService>();

    builder.Services.AddScoped<ISMTPService, SMTPService>();
    builder.Services.AddScoped<IFCMService, FCMService>();
    builder.Services.AddScoped<IAppConfigurationService, AppConfigurationService>();
    builder.Services.AddScoped<IDatabaseConfigService, DatabaseConfigService>();
    builder.Services.AddScoped<IIntegrationService, IntegrationService>();
    builder.Services.AddScoped<IConfigStatusService, ConfigStatusService>();
    builder.Services.AddScoped<IDigitalVaultService, DigitalVaultService>();
    builder.Services.AddScoped<IRAConfigurationService, RAConfigurationService>();
    builder.Services.AddScoped<IPriceModelConfigurationService, PriceModelConfigurationService>();
    builder.Services.AddScoped<IOrganizationConfigurationService, OrganizationConfigurationService>();
    builder.Services.AddScoped<IFieldOptionsService, FieldOptionsService>();
    builder.Services.AddScoped<IOnboardingMethodsService, OnboardingMethodsService>();
    builder.Services.AddScoped<IBannerConfigurationService, BannerConfigurationService>();
    builder.Services.AddScoped<IBannerConfigurationRepository, BannerConfigurationRepository>();
    builder.Services.AddScoped<IBannerTextRepository, BannerTextRepository>();

    builder.Services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();

    //builder.Services.AddDbContext<configurationsContext>(options =>
    //   options.UseMySql(builder.Configuration.GetConnectionString("ConfigurationsConnString"),
    //   new MySqlServerVersion("8.0.12-mysql")));

    builder.Services.AddDbContext<configurationsContext>(options =>
        options.UseNpgsql(configurationConnectionString));

    builder.Services.AddHttpClient("ignoreSSL");
}
