using Grpc.Core;
using ITI.FleetPulse.Shared.Protos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ITI.FleetPulse.ApiGateway.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class VehiclesController : ControllerBase
{
    private readonly VehicleOperationsService.VehicleOperationsServiceClient _client;

    public VehiclesController(VehicleOperationsService.VehicleOperationsServiceClient client)
    {
        _client = client;
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> RegisterVehicle([FromBody] RegisterVehicleRequest request)
    {
        try
        {
            var reply = await _client.RegisterVehicleAsync(request);
            return Ok(reply);
        }
        catch (RpcException ex)
        {
            return StatusCode(502, new { error = ex.Status.Detail });
        }
    }

    [HttpGet("{vehicleId}")]
    public async Task<IActionResult> GetVehicle(string vehicleId)
    {
        try
        {
            var reply = await _client.GetVehicleAsync(new GetVehicleRequest { VehicleId = vehicleId });
            return Ok(reply);
        }
        catch (RpcException ex) when (ex.StatusCode == Grpc.Core.StatusCode.NotFound)
        {
            return NotFound();
        }
        catch (RpcException ex)
        {
            return StatusCode(502, new { error = ex.Status.Detail });
        }
    }
}