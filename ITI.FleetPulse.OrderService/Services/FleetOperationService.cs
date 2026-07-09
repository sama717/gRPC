using System.Collections.Concurrent;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using ITI.FleetPulse.Shared.Protos;

namespace ITI.FleetPulse.OrderService.Services;

public class FleetOperationService : FleetOperationsService.FleetOperationsServiceBase
{
    private static readonly ConcurrentDictionary<string, Order> _orders = new();
    
    public override Task<OrderReply> CreateOrder(CreateOrderRequest request, ServerCallContext context)
    {
        var order = new Order
        {
            OrderId = Guid.NewGuid().ToString(),
            CustomerName = request.CustomerName,
            Status = DeliveryStatus.Pending,
            RequestedAt = Timestamp.FromDateTime(DateTime.UtcNow),
            EstimatedDeliveryTime = Duration.FromTimeSpan(TimeSpan.FromDays(3))
        };

        order.Items.AddRange(request.Items);
        order.ExtraInfo.Add(request.ExtraInfo);

        if (request.DeliveryNotes is not null)
            order.DeliveryNotes = request.DeliveryNotes;
        
        switch (request.PackageDetailsCase)
        {
            case CreateOrderRequest.PackageDetailsOneofCase.FragilePackage:
                order.FragilePackage = request.FragilePackage;
                break;
            case CreateOrderRequest.PackageDetailsOneofCase.ColdPackage:
                order.ColdPackage = request.ColdPackage;
                break;
            case CreateOrderRequest.PackageDetailsOneofCase.StandardPackage:
                order.StandardPackage = request.StandardPackage;
                break;
            case CreateOrderRequest.PackageDetailsOneofCase.None:
                break;
            default:
                throw new ArgumentOutOfRangeException();
        }

        _orders[order.OrderId] = order;

        return Task.FromResult(new OrderReply { Order = order });
    }
    
    public override Task<OrderReply> GetOrder(GetOrderRequest request, ServerCallContext context)
    {
        if (!_orders.TryGetValue(request.OrderId, out var order))
        {
            throw new RpcException(new Status(StatusCode.NotFound, $"Order '{request.OrderId}' not found."));
        }

        return Task.FromResult(new OrderReply { Order = order });
    }

    public override Task<OrderReply> UpdateOrderStatus(UpdateOrderStatusRequest request, ServerCallContext context)
    {
        if (!_orders.TryGetValue(request.OrderId, out var order))
        {
            throw new RpcException(new Status(StatusCode.NotFound, $"Order '{request.OrderId}' not found."));
        }

        order.Status = request.NewStatus;

        return Task.FromResult(new OrderReply { Order = order });
    }

    public override Task<ListOrdersReply> ListOrders(ListOrdersRequest request, ServerCallContext context)
    {
        var reply = new ListOrdersReply();

        var filtered = request.StatusFilter == DeliveryStatus.Unspecified
            ? _orders.Values
            : _orders.Values.Where(o => o.Status == request.StatusFilter);

        reply.Orders.AddRange(filtered);

        return Task.FromResult(reply);
    }
    
    public override async Task TrackOrderStatus(
        GetOrderRequest request,
        IServerStreamWriter<OrderStatusUpdate> responseStream,
        ServerCallContext context)
    {
        if (!_orders.TryGetValue(request.OrderId, out var order))
        {
            throw new RpcException(new Status(StatusCode.NotFound, $"Order '{request.OrderId}' not found."));
        }

        var stages = new[]
        {
            DeliveryStatus.Pending,
            DeliveryStatus.InTransit,
            DeliveryStatus.Delivered
        };

        foreach (var stage in stages)
        {
            if (context.CancellationToken.IsCancellationRequested)
                break;

            order.Status = stage;

            await responseStream.WriteAsync(new OrderStatusUpdate
            {
                OrderId = order.OrderId,
                Status = stage
            });

            await Task.Delay(TimeSpan.FromSeconds(2), context.CancellationToken);
        }
    }
}