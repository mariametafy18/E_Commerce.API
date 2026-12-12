using AutoMapper;
using E_Commerce.Application.Common;
using E_Commerce.Application.Contracts;
using E_Commerce.Application.DTOs;
using E_Commerce.Application.DTOs.Orders;
using E_Commerce.Application.Specifications;
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities.Orders;
using E_Commerce.Domain.Entities.Product;

namespace E_Commerce.Application.Services;

public class OrderService : IOrderService
{
    private readonly IBasketRepository basketRepository;
    private readonly IUnitOfWork unitOfWork;
    private readonly IMapper mapper;

    public OrderService(IBasketRepository basketRepository, IUnitOfWork unitOfWork, IMapper mapper)
    {
        this.basketRepository = basketRepository;
        this.unitOfWork = unitOfWork;
        this.mapper = mapper;
    }
    public async Task<Result<OrderToReturn>> CreateOrderAsync(OrderDto orderDto, string email)
    {
        var basket = await basketRepository.GetBasketAsync(orderDto.BasketId);

        if (basket == null)
            return Result<OrderToReturn>.Fail(Error.NotFound("Basket.NotFound", $"Basket with Id : {orderDto.BasketId} is not found"));

        if (basket.Items.Count == 0)
            return Result<OrderToReturn>.Fail(Error.Validation("Basket is empty", $"Basket with Id : {orderDto.BasketId} is Empty"));

        var orderItems = new List<OrderItem>(basket.Items.Count);
        var productIds = basket.Items.Select(x => x.Id).ToHashSet();
        var products = (await unitOfWork.GetRepository<Product, int>().GetAllAsync(new ProductWithIdSpec(productIds)))
             .ToDictionary(x => x.Id);

        foreach (var item in basket.Items)
        {
            if (!products.TryGetValue(item.Id, out var product))
                return Result<OrderToReturn>.Fail(Error.NotFound("Product.NotFound", $"Product with Id : {item.Id} is not found"));

            orderItems.Add(new OrderItem()
            {
                Price = product.Price,
                Quantity = item.Quantity,
                Product = new ProductItemOrdered()
                {
                    PictureUrl = product.PictureUrl,
                    ProductId = product.Id,
                    ProductName = product.Name,
                }
            });
        }

        var orderAddress = mapper.Map<OrderAddress>(orderDto.ShipToAddress);

        var deliveryMethod = await unitOfWork.GetRepository<DeliveryMethod, int>()
                               .GetByIdAsync(orderDto.DeliveryMethodId);

        if (deliveryMethod == null)
            return Result<OrderToReturn>.Fail(Error.NotFound("deliveryMethod.NotFound", $"deliveryMethod with Id : {orderDto.DeliveryMethodId} is not found"));

        var subTotal = orderItems.Sum(x => x.Price * x.Quantity);

        var order = new Order(email, orderAddress, deliveryMethod, orderItems, subTotal);

        unitOfWork.GetRepository<Order, Guid>().Add(order);
        var result = await unitOfWork.SaveChangerAsync();
        if (result == 0)
            return Result<OrderToReturn>.Fail(Error.Failure("Order is not saved", "cannot create an order"));

        await basketRepository.DeleteBasketasync(orderDto.BasketId);
        return Result<OrderToReturn>.Ok(mapper.Map<OrderToReturn>(order));

    }

    public async Task<Result<IReadOnlyList<OrderToReturn>>> GetAllOrdersForUserAsync(string email)
    {
        var orders = await unitOfWork.GetRepository<Order, Guid>().GetAllAsync(new OrdersSpec(email));

        if(!orders.Any())
            return Result<IReadOnlyList<OrderToReturn>>.Fail(Error.NotFound("Orders.NotFound", $"There is no orders for this user with email {email}"));

        return Result<IReadOnlyList<OrderToReturn>>.Ok(mapper.Map<IReadOnlyList<OrderToReturn>>(orders));
    }

    public async Task<Result<IReadOnlyList<DeliveryMethodDto>>> GetDeliveryMethodAsync()
    {
        var methods = await unitOfWork.GetRepository<DeliveryMethod, int>().GetAllAsync();
        if(methods.Any())
            return Result<IReadOnlyList<DeliveryMethodDto>>.Ok(mapper.Map<IReadOnlyList<DeliveryMethodDto>>(methods));

        return Result<IReadOnlyList<DeliveryMethodDto>>.Fail(Error.NotFound("deliveryMethod.NotFound", $"Delivery Methods aren't found"));
    }

    public async Task<Result<OrderToReturn>> GetOrderByIdAndEmailForUserAsync(Guid id, string email)
    {
        var order = await unitOfWork.GetRepository<Order, Guid>().GetByIdAsync(new OrdersSpec(id, email));
        if (order is null)
            return Result<OrderToReturn>.Fail(Error.NotFound("Order.NotFound", $"There is no orders for this user with email {email}"));

        return Result<OrderToReturn>.Ok(mapper.Map<OrderToReturn>(order));

    }
}
