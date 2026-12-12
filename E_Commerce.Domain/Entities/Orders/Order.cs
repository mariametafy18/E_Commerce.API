using E_Commerce.Domain.Entities.Common;
using System.ComponentModel.DataAnnotations.Schema;

namespace E_Commerce.Domain.Entities.Orders;

public class Order : BaseEntity<Guid>
{
    public Order()
    {
        
    }
    public Order(string payerEmail, OrderAddress shipToAddress, DeliveryMethod deliveryMethod, ICollection<OrderItem> items, decimal subTotal)
    {
        PayerEmail = payerEmail;
        ShipToAddress = shipToAddress;
        DeliveryMethod = deliveryMethod;
        Items = items;
        SubTotal = subTotal;
    }

    public string PayerEmail { get; set; } = default!;
    public DateTimeOffset OrderDate { get; set; } = DateTimeOffset.Now;
    public OrderStatus Status { get; set; } = OrderStatus.Pending;
    public OrderAddress ShipToAddress { get; set; } = default!;
    public DeliveryMethod DeliveryMethod { get; set; } = default!;
    public int DeliveryMehodId { get; set; } = default!;
    public ICollection<OrderItem> Items { get; set; } = [];
    public decimal SubTotal { get; set; }
    [NotMapped]
    public decimal Total { get; set; }

}
