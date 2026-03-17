using api.Dtos;
using api.Services.Provided;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrderController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrderController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    [HttpGet("{orderId}")]
    public ActionResult<OrderDTO> GetOrder(long orderId)
    {
        var order = _orderService.GetOrderById(orderId);
        return Ok(order);
    }

    [HttpGet("search")]
    public ActionResult<List<OrderDTO>> FindOrders([FromQuery] string memorableName)
    {
        var orders = _orderService.FindOrder(memorableName);
        return Ok(orders);
    }

    [HttpPost]
    public ActionResult<OrderDTO> CreateOrder([FromBody] OrderDTO incomingOrder)
    {
        var outgoingOrder = _orderService.CreateOrder(incomingOrder);
        return CreatedAtAction(nameof(GetOrder), new { orderId = outgoingOrder.OrderId }, outgoingOrder);
    }

    [HttpPut]
    public ActionResult<OrderDTO> UpdateOrder([FromBody] OrderDTO incomingOrder)
    {
        var outgoingOrder = _orderService.UpdateOrder(incomingOrder);
        return Ok(outgoingOrder);
    }

    [HttpPost("{orderId}/checkout")]
    public ActionResult<CheckoutDTO> CheckoutOrder(long orderId)
    {
        var checkout = _orderService.CheckoutOrder(orderId);
        return Ok(checkout);
    }

    [HttpDelete("{orderId}")]
    public ActionResult DeleteOrder(long orderId)
    {
        _orderService.DeleteOrder(orderId);
        return NoContent();
    }
}
