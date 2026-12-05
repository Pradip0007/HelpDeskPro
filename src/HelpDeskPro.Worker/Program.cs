using HelpDeskPro.Worker;

var builder = Host.CreateApplicationBuilder(args);

builder.AddServiceDefaults();          // <-- ADD (workers get telemetry + discovery + health too)

builder.Services.AddHostedService<Worker>();

var host = builder.Build();
host.Run();
