using FluentValidation;
using FluentValidation.AspNetCore;
using GeoBatch.Api.Data;
using GeoBatch.Api.Interfaces;
using GeoBatch.Api.Services;
using GeoBatch.Api.Validation;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using Polly;
using Polly.Extensions.Http;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

// Add controllers and FluentValidation
builder.Services.AddControllers()
    .AddJsonOptions(o =>
    {
        o.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
        o.JsonSerializerOptions.WriteIndented = true;
    });
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<BatchRequestValidator>();

// EF Core with SQL Server
builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

// HttpClient for FreeGeoIP with retry + timeout
builder.Services.AddHttpClient<IFreeGeoIpClient, FreeGeoIpClient>((sp, client) =>
{
    var cfg = sp.GetRequiredService<IConfiguration>();
    var baseUrl = cfg["FreeGeoIp:BaseUrl"];
    client.BaseAddress = new Uri(baseUrl);
    client.Timeout = TimeSpan.FromSeconds(10);
}).AddPolicyHandler(HttpPolicyExtensions
    .HandleTransientHttpError() // retries on network failure or 5xx
    .OrResult(r => (int)r.StatusCode == 429 || (int)r.StatusCode == 503) // also retry on rate limit or service unavailable
    .WaitAndRetryAsync(3, retryAttempt => TimeSpan.FromMilliseconds(200 * retryAttempt))); // retry 3 times with backoff;

// Background batch queue + worker
builder.Services.AddSingleton<IBatchQueue, BatchQueue>();
builder.Services.AddHostedService<BatchWorker>();
builder.Services.AddScoped<IGeoService, GeoService>();
builder.Services.AddSingleton<IClock, SystemClock>();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "GeoBatch API",
        Version = "v1",
        Description = "Geolocate IPs using freegeoip.app with batch background processing."
    });
});

var app = builder.Build();

// Auto-migrate DB on startup (optional)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();