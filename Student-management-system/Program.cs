using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using Student_management_system.Authentication;
using Student_management_system.Data;
using Student_management_system.Middleware;
using Student_management_system.Repositories;
using Student_management_system.Services;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Configure Serilog
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.Console()
    .WriteTo.File("logs/log-.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog();

// Add services to the container
builder.Services.AddControllers();

// Add DbContext
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") 
    ?? "Server=(localdb)\\mssqllocaldb;Database=StudentManagementDb;Integrated Security=true;";

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

// Add Repository and Service
builder.Services.AddScoped<IStudentRepository, StudentRepository>();
builder.Services.AddScoped<IStudentService, StudentService>();

// Configure JWT Settings
var jwtSection = builder.Configuration.GetSection("JwtSettings");
var jwtSettings = jwtSection.Get<JwtSettings>() ?? new JwtSettings
{
    SecretKey = "your-super-secret-key-change-this-in-production-at-least-32-characters",
    Issuer = "StudentManagementAPI",
    Audience = "StudentManagementClient",
    ExpirationMinutes = 60
};

builder.Services.Configure<JwtSettings>(jwtSection);

// Add JWT Authentication
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtSettings.Issuer,
            ValidAudience = jwtSettings.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.SecretKey))
        };
    });

// Add OpenAPI (built-in .NET 10)
builder.Services.AddOpenApi();

// Add CORS policy
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Apply migrations
using (var scope = app.Services.CreateScope())
{
    try
    {
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        dbContext.Database.Migrate();
    }
    catch (Exception ex)
    {
        Log.Error(ex, "Error during database migration");
    }
}

// Configure HTTP pipeline
if (app.Environment.IsDevelopment())
{
    // Map OpenAPI endpoint
    app.MapOpenApi();

    // Serve Swagger UI from CDN at root
    app.MapGet("/", () => Results.Content(GetSwaggerHtml(), "text/html"))
        .ExcludeFromDescription();
}

app.UseMiddleware<GlobalExceptionHandlingMiddleware>();
app.UseCors("AllowAngular");
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();

// Swagger UI HTML served from CDN with better error handling
static string GetSwaggerHtml() => @"
<!DOCTYPE html>
<html lang='en'>
<head>
    <meta charset='UTF-8'>
    <title>Student Management API - Swagger UI</title>
    <meta name='viewport' content='width=device-width, initial-scale=1'>
    <link rel='stylesheet' type='text/css' href='https://cdn.jsdelivr.net/npm/swagger-ui-dist@4/swagger-ui.css' >
    <style>
        html{ box-sizing: border-box; overflow: -moz-scrollbars-vertical; overflow-y: scroll; }
        *,*:before,*:after { box-sizing: inherit; }
        body { margin:0; padding: 0; }
    </style>
</head>
<body>
    <div id='swagger-ui'></div>
    <script src='https://cdn.jsdelivr.net/npm/swagger-ui-dist@4/swagger-ui-bundle.js'></script>
    <script>
        window.onload = function() {
            SwaggerUIBundle({
                url: '/openapi/v1.json',
                dom_id: '#swagger-ui',
                presets: [
                    SwaggerUIBundle.presets.apis
                ],
                layout: 'BaseLayout',
                deepLinking: true,
                onComplete: function() {
                    console.log('Swagger UI loaded successfully');
                },
                onFailure: function(error) {
                    console.error('Error loading Swagger UI:', error);
                    document.getElementById('swagger-ui').innerHTML = '<h2>Error: Could not load API documentation</h2><p>Check browser console for details.</p>';
                }
            });
        };
    </script>
</body>
</html>";
