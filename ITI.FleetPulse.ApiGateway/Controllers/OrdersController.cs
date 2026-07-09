using System.Runtime.CompilerServices;
using Grpc.Core;
using ITI.FleetPulse.Shared.Protos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ITI.FleetPulse.ApiGateway.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OrdersController : ControllerBase
{
    private readonly FleetOperationsService.FleetOperationsServiceClient _client;

    public OrdersController(FleetOperationsService.FleetOperationsServiceClient client)
    {
        _client = client;
    }

    [HttpPost]
    public async Task<IActionResult> CreateOrder([FromBody] CreateOrderRequest request)
    {
        try
        {
            var reply = await _client.CreateOrderAsync(request);
            return Ok(reply);
        }
        catch (RpcException ex)
        {
            return StatusCode(502, new { error = ex.Status.Detail });
        }
    }

    [HttpGet("{orderId}")]
    public async Task<IActionResult> GetOrder(string orderId)
    {
        try
        {
            var reply = await _client.GetOrderAsync(new GetOrderRequest { OrderId = orderId });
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

    [HttpGet("{orderId}/track")]
    public async IAsyncEnumerable<OrderStatusUpdate> TrackOrderStatus(
        string orderId,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        using var call = _client.TrackOrderStatus(new GetOrderRequest { OrderId = orderId }, cancellationToken: cancellationToken);

        await foreach (var update in call.ResponseStream.ReadAllAsync(cancellationToken))
        {
            yield return update;
        }
    }

    [HttpPut("{orderId}/status")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateOrderStatus(string orderId, [FromBody] DeliveryStatus newStatus)
    {
        try
        {
            var reply = await _client.UpdateOrderStatusAsync(new UpdateOrderStatusRequest
            {
                OrderId = orderId,
                NewStatus = newStatus
            });
            return Ok(reply);
        }
        catch (RpcException ex)
        {
            return StatusCode(502, new { error = ex.Status.Detail });
        }
    }

    [HttpGet]
    public async Task<IActionResult> ListOrders([FromQuery] DeliveryStatus statusFilter = DeliveryStatus.Unspecified)
    {
        try
        {
            var reply = await _client.ListOrdersAsync(new ListOrdersRequest { StatusFilter = statusFilter });
            return Ok(reply);
        }
        catch (RpcException ex)
        {
            return StatusCode(502, new { error = ex.Status.Detail });
        }
    }
}