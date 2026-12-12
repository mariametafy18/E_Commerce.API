using E_Commerce.Application.DTOs.Identity;

namespace E_Commerce.Application.DTOs.Orders;

public class OrderToReturn
{
    public Guid Id { get; set; }
    public string PayerEmail { get; set; } = default!;
    public DateTimeOffset OrderDate { get; set; } = DateTimeOffset.Now;
    public AddressDto ShipToAddress { get; set; } = default!;
    public string DeliveryMethod { get; set; } = default!;
    public decimal DeliveryMethodCost { get; set; }
    public string Status { get; set; } = default!;
    public decimal SubTotal { get; set; }
    public decimal Total { get; set; }

}
