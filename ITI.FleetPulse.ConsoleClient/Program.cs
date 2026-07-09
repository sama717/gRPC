using Grpc.Net.Client;
using ITI.FleetPulse.Shared.Protos;

using var channel = GrpcChannel.ForAddress("http://localhost:5168");

var orderClient = new FleetOperationsService.FleetOperationsServiceClient(channel);
var vehicleClient = new VehicleOperationsService.VehicleOperationsServiceClient(channel);

Console.WriteLine("--- Registering a vehicle ---");
var vehicleReply = await vehicleClient.RegisterVehicleAsync(new RegisterVehicleRequest
{
    PlateNumber = "ABC-1234",
    VehicleType = VehicleType.Van,
    CapacityKg = 500
});
Console.WriteLine($"Registered vehicle: {vehicleReply.Vehicle.VehicleId} ({vehicleReply.Vehicle.PlateNumber})");

Console.WriteLine("\n--- Creating an order ---");
var createRequest = new CreateOrderRequest
{
    CustomerName = "Sama",
    StandardPackage = new StandardPackage()
};
createRequest.Items.Add(new OrderItem
{
    ProductName = "Laptop",
    Quantity = 1,
    Price = 20000,
    WeightKg = 2.5
});

var orderReply = await orderClient.CreateOrderAsync(createRequest);
Console.WriteLine($"Created order: {orderReply.Order.OrderId}, status: {orderReply.Order.Status}");

Console.WriteLine("\n--- Getting the order ---");
var getReply = await orderClient.GetOrderAsync(new GetOrderRequest { OrderId = orderReply.Order.OrderId });
Console.WriteLine($"Fetched order for: {getReply.Order.CustomerName}");

Console.WriteLine("\n--- Updating order status ---");
var updateReply = await orderClient.UpdateOrderStatusAsync(new UpdateOrderStatusRequest
{
    OrderId = orderReply.Order.OrderId,
    NewStatus = DeliveryStatus.InTransit
});
Console.WriteLine($"Updated status: {updateReply.Order.Status}");

Console.WriteLine("\n--- Listing all orders ---");
var listReply = await orderClient.ListOrdersAsync(new ListOrdersRequest
{
    StatusFilter = DeliveryStatus.Unspecified
});
foreach (var o in listReply.Orders)
{
    Console.WriteLine($"- {o.OrderId} | {o.CustomerName} | {o.Status}");
}

Console.WriteLine("\n--- Getting the vehicle ---");
var getVehicleReply = await vehicleClient.GetVehicleAsync(new GetVehicleRequest
{
    VehicleId = vehicleReply.Vehicle.VehicleId
});
Console.WriteLine($"Fetched vehicle: {getVehicleReply.Vehicle.PlateNumber}, type: {getVehicleReply.Vehicle.VehicleType}");