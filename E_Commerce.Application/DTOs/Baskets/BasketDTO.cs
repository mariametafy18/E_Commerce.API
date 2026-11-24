using E_Commerce.Domain.Entities.Basket;

namespace E_Commerce.Application.DTOs.Baskets;

public class BasketDTO
{
    public string Id { get; set; }
    public ICollection<BasketItemDto> Items { get; set; } = [];
}
