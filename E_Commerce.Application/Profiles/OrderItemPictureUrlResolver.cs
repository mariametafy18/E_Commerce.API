using AutoMapper;
using AutoMapper.Execution;
using E_Commerce.Application.DTOs.Orders;
using E_Commerce.Application.DTOs.Products;
using E_Commerce.Domain.Entities.Orders;
using E_Commerce.Domain.Entities.Product;
using Microsoft.Extensions.Options;
using static E_Commerce.Application.Profiles.PictureUrlResolver;

namespace E_Commerce.Application.Profiles;

public class OrderItemPictureUrlResolver : IValueResolver<OrderItem, OrderItemDto, string>
{
    private readonly UrlSetting urlSetting;

    public OrderItemPictureUrlResolver(IOptions<UrlSetting> options)
    {
    }
    public string Resolve(OrderItem source, OrderItemDto destination, string destMember, ResolutionContext context)
    {
        var baseUrl = urlSetting.BaseUrl.TrimEnd('/');
        var path = source.Product.PictureUrl.TrimStart('/');
        return $"{baseUrl}/Files/{path}";
    }
}
