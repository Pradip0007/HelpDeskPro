var builder = DistributedApplication.CreateBuilder(args);

// Day 0: just the API. Every later day adds resources here (SQL Day 10, Redis Day 19, RabbitMQ Day 20, web Day 24 ...).
builder.AddProject<Projects.HelpDeskPro_Api>("api")
    .WithExternalHttpEndpoints()          // reachable from the browser / curl (not only from other resources)
    .WithHttpHealthCheck("/health");      // the dashboard shows Healthy/Unhealthy using ServiceDefaults' /health

builder.Build().Run();