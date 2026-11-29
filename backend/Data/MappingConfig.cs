using Mapster;
using MiniStore.Api.DTOs;
using MiniStore.Api.Entities;

namespace MiniStore.Api.Data;

public static class MappingConfig
{
    public static void RegisterMappings()
    {
        // تهيئة المنتجات
        TypeAdapterConfig<Product, ProductDto>.NewConfig();
        TypeAdapterConfig<CreateProductDto, Product>.NewConfig();

        // تهيئة بنود الطلب
        TypeAdapterConfig<OrderItem, OrderItemResponseDto>
            .NewConfig()
            .Map(dest => dest.ProductName, src => src.Product.Name)
            .Map(dest => dest.TotalPrice, src => src.UnitPrice * src.Quantity);

        // تهيئة الطلب كاملاً
        TypeAdapterConfig<Order, OrderResponseDto>
            .NewConfig()
            .Map(dest => dest.Items, src => src.Items);
    }
}