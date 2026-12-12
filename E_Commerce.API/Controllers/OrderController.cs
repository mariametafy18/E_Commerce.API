using E_Commerce.Application.Contracts;
using E_Commerce.Application.DTOs;
using E_Commerce.Application.DTOs.Orders;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.API.Controllers;

public class OrderController : ApiBaseController
{
    private readonly IOrderService orderService;

    public OrderController(IOrderService orderService)
    {
        this.orderService = orderService;
    }

    [Authorize]
    [HttpPost]
    public async Task<ActionResult<OrderToReturn>> CreateOrder(OrderDto orderDto)
    {
        return ToActionResult(await orderService.CreateOrderAsync(orderDto, GetEmailFromToken()));
    }
    [Authorize]
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<OrderToReturn>>> GetAllOrdersForUser()
    {
        return ToActionResult(await orderService.GetAllOrdersForUserAsync(GetEmailFromToken()));
    }
    [Authorize]
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<OrderToReturn>> GetOrderForUserById(Guid id)
    {
        return ToActionResult(await orderService.GetOrderByIdAndEmailForUserAsync(id, GetEmailFromToken()));
    }
    [AllowAnonymous] //pre login or pre registration
    [HttpGet("DeliveryMethod")]
    public async Task<ActionResult<IReadOnlyList<DeliveryMethodDto>>> GetDeliveryMethod()
    {
        return ToActionResult(await orderService.GetDeliveryMethodAsync());
    }
}
