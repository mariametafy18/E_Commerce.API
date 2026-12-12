using E_Commerce.Application.Common;
using E_Commerce.Application.DTOs;
using E_Commerce.Application.DTOs.Orders;

namespace E_Commerce.Application.Contracts;

public interface IOrderService
{
    Task<Result<OrderToReturn>> CreateOrderAsync(OrderDto orderDto, string email);
    Task<Result<IReadOnlyList<OrderToReturn>>> GetAllOrdersForUserAsync(string email);
    Task<Result<OrderToReturn>> GetOrderByIdAndEmailForUserAsync(Guid id, string email);
    Task<Result<IReadOnlyList<DeliveryMethodDto>>> GetDeliveryMethodAsync();
}
