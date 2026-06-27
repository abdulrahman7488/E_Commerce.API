using AutoMapper;
using E_Commerce.Application.DTOs;
using E_Commerce.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;


namespace E_Commerce.Application.Helpers;

public class PictureUrlResolver : IValueResolver<Product, ProductDto, string>
{
    private readonly IConfiguration _config;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public PictureUrlResolver(IConfiguration config, IHttpContextAccessor httpContextAccessor)
    {
        _config = config;
        _httpContextAccessor = httpContextAccessor;
    }

    public string Resolve(Product source, ProductDto destination, string destMember, ResolutionContext context)
    {
        if (!string.IsNullOrEmpty(source.PictureUrl))
        {
            var request = _httpContextAccessor.HttpContext?.Request;
            if (request is not null)
            {
                var baseUrl = $"{request.Scheme}://{request.Host}";
                return $"{baseUrl}/{source.PictureUrl}";
            }
        }
        return string.Empty;
    }
}
