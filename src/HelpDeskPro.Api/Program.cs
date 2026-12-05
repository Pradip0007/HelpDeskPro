var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();          // <-- ADD: OpenTelemetry, health checks, service discovery, resilience (HelpDeskPro.ServiceDefaults)

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

app.MapDefaultEndpoints();             // <-- ADD: /health (readiness) and /alive (liveness) - mapped in Development only by default

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
