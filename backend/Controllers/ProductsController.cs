using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniStore.Api.Data;
using MiniStore.Api.DTOs;
using MiniStore.Api.Entities;

namespace MiniStore.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly AppDbContext _context;

    public ProductsController(AppDbContext context)
    {
        _context = context;
    }

    // عرض جميع المنتجات متاح للجميع بدون مصادقة
    [HttpGet]
    public async Task<ActionResult<List<ProductDto>>> GetAll()
    {
        var products = await _context.Products
            .AsNoTracking()
            .ProjectToType<ProductDto>()
            .ToListAsync();

        return Ok(products);
    }

    // تفاصيل منتج محدد بالـ ID
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProductDto>> GetById(int id)
    {
        var product = await _context.Products
            .AsNoTracking()
            .Where(p => p.Id == id)
            .ProjectToType<ProductDto>()
            .FirstOrDefaultAsync();

        if (product == null)
            return NotFound(new { message = "المنتج غير موجود" });

        return Ok(product);
    }

    // إضافة منتج جديد (محمي بصلاحية المدير Admin فقط)
    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<ActionResult<ProductDto>> Create([FromBody] CreateProductDto dto)
    {
        var product = dto.Adapt<Product>();

        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        var responseDto = product.Adapt<ProductDto>();
        return CreatedAtAction(nameof(GetById), new { id = product.Id }, responseDto);
    }
}