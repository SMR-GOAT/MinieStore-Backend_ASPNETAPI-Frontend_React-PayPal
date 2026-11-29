namespace MiniStore.Api.DTOs;

public record ProductDto(
    int Id,
    string Name,
    string Description,
    decimal Price,
    string ImageUrl,
    int Stock
);

public record CreateProductDto(
    string Name,
    string Description,
    decimal Price,
    string ImageUrl,
    int Stock
);

public record OrderItemRequestDto(int ProductId, int Quantity);

public record CreateOrderRequestDto(List<OrderItemRequestDto> Items);

public record OrderItemResponseDto(
    int ProductId,
    string ProductName,
    decimal UnitPrice,
    int Quantity,
    decimal TotalPrice
);

public record OrderResponseDto(
    int Id,
    string OrderNumber,
    decimal TotalAmount,
    string Status,
    DateTime CreatedAt,
    List<OrderItemResponseDto> Items
);