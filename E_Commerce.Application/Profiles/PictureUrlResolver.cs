using AutoMapper;
using E_Commerce.Application.DTOs.Products;
using E_Commerce.Domain.Entities.Product;
using Microsoft.Extensions.Options;

namespace E_Commerce.Application.Profiles
{
    public class PictureUrlResolver : IValueResolver<Product, ProductDto, string>
    {

        private readonly UrlSetting urlSetting;

        public PictureUrlResolver(IOptions<UrlSetting> options)
        {
            urlSetting = options.Value;
        }
        public string Resolve(Product source, ProductDto destination, string destMember, ResolutionContext context)
        {
            var baseUrl = urlSetting.BaseUrl.TrimEnd('/');
            var path = source.PictureUrl.TrimStart('/');
            return $"{baseUrl}/Files/{path}";
        }
        public class UrlSetting
        {
            public string BaseUrl { get; set; }
        }
    }
}
