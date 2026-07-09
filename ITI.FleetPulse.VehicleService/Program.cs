using ITI.FleetPulse.VehicleService.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddGrpc();

var app = builder.Build();

app.MapGrpcService<VehicleOperationService>();

app.MapGet("/", () => "Communication with gRPC endpoints must be made through a gRPC client...");


app.Run();