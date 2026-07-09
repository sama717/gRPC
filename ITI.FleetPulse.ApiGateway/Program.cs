using System.Text;
using Grpc.Net.ClientFactory;
using ITI.FleetPulse.Shared.Auth;
using ITI.FleetPulse.Shared.Protos;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

AppContext.SetSwitch("System.Net.Http.SocketsHttpHandler.Http2UnencryptedSupport", true);

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = JwtSettings.Issuer,
            ValidAudience = JwtSettings.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(JwtSettings.SecretKey))
        };
    });

builder.Services.AddAuthorization();

// --- gRPC clients via AddGrpcClient (IHttpClientFactory-backed, matches instructor's pattern) ---
builder.Services.AddGrpcClient<FleetOperationsService.FleetOperationsServiceClient>(o =>
{
    o.Address = new Uri(builder.Configuration["GrpcServices:OrderService"]!);
});

builder.Services.AddGrpcClient<VehicleOperationsService.VehicleOperationsServiceClient>(o =>
{
    o.Address = new Uri(builder.Configuration["GrpcServices:VehicleService"]!);
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();