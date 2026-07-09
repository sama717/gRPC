using System.Collections.Concurrent;
using Grpc.Core;
using ITI.FleetPulse.Shared.Protos;

namespace ITI.FleetPulse.VehicleService.Services;

public class VehicleOperationService : VehicleOperationsService.VehicleOperationsServiceBase
{
    private static readonly ConcurrentDictionary<string, Vehicle> _vehicles = new();

    public override Task<VehicleReply> RegisterVehicle(RegisterVehicleRequest request, ServerCallContext context)
    {
        var vehicle = new Vehicle
        {
            VehicleId = Guid.NewGuid().ToString(),
            PlateNumber = request.PlateNumber,
            VehicleType = request.VehicleType,
            CapacityKg = request.CapacityKg,
            IsActive = true
        };

        _vehicles[vehicle.VehicleId] = vehicle;

        return Task.FromResult(new VehicleReply { Vehicle = vehicle });
    }

    public override Task<VehicleReply> GetVehicle(GetVehicleRequest request, ServerCallContext context)
    {
        if (!_vehicles.TryGetValue(request.VehicleId, out var vehicle))
        {
            throw new RpcException(new Status(StatusCode.NotFound, $"Vehicle '{request.VehicleId}' not found."));
        }

        return Task.FromResult(new VehicleReply { Vehicle = vehicle });
    }
}