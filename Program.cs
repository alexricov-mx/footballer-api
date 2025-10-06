using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new()
    {
        Title = "API Footballer - Backend Service",
        Version = "v1",
        Description = "API backend para el sistema de gestión de torneos de fútbol",
        Contact = new()
        {
            Name = "API Footballer",
            Email = "contact@api-footballer.com"
        }
    });
});

// Add controllers
builder.Services.AddControllers();

// Add HTTP client for external requests
builder.Services.AddHttpClient();

// Add CORS for development
builder.Services.AddCors(options =>
{
    options.AddPolicy("DevelopmentPolicy", policy =>
    {
        policy.WithOrigins(
                "https://localhost:7003",
                "http://localhost:7004",
                "https://localhost:7001",
                "http://localhost:5001"
              )
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "API Footballer v1");
        c.RoutePrefix = "swagger";
        c.DocumentTitle = "API Footballer - Backend Service";
        c.DefaultModelsExpandDepth(-1);
        c.DisplayRequestDuration();
        c.EnableTryItOutByDefault();
        
        // Custom CSS for better appearance
        c.InjectStylesheet("/swagger-ui/custom.css");
    });
}

// CORS must be before routing and authorization
app.UseCors("DevelopmentPolicy");

app.UseHttpsRedirection();

// Enable static files for custom CSS
app.UseStaticFiles();

// Add routing
app.UseRouting();

// Map controllers
app.MapControllers();

// Redirect root to swagger
app.MapGet("/", () => Results.Redirect("/swagger"));

// WeatherForecast endpoint for testing
var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
    {
        var forecast = Enumerable.Range(1, 5).Select(index =>
                new WeatherForecast
                (
                    DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                    Random.Shared.Next(-20, 55),
                    summaries[Random.Shared.Next(summaries.Length)]
                ))
            .ToArray();
        return forecast;
    })
    .WithName("GetWeatherForecast");

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}