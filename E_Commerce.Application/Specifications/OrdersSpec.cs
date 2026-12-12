using E_Commerce.Domain.Entities.Orders;

namespace E_Commerce.Application.Specifications;

public class OrdersSpec : BaseSpecification<Order, Guid>
{
    public OrdersSpec(string email) : base(x => x.PayerEmail == email)
    {
        AddInclude(x => x.DeliveryMethod);
        AddInclude(x => x.Items);
        AddOrderByDesc(x => x.OrderDate);
    }
    public OrdersSpec(Guid id, string email) : base(x => x.PayerEmail == email && x.Id == id)
    {
        AddInclude(x => x.DeliveryMethod);
        AddInclude(x => x.Items);
    }
}
