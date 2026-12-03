using Microsoft.EntityFrameworkCore;
using MiniStore.Api.Entities;

namespace MiniStore.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(u => u.Email).IsUnique();
            entity.Property(u => u.FullName).HasMaxLength(100).IsRequired();
            entity.Property(u => u.Email).HasMaxLength(150).IsRequired();
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.Property(p => p.Name).HasMaxLength(150).IsRequired();
            entity.Property(p => p.Price).HasPrecision(18, 2);
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.Property(o => o.TotalAmount).HasPrecision(18, 2);
        });

        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.Property(oi => oi.UnitPrice).HasPrecision(18, 2);
        });

        // هاش كلمة المرور مسبقاً لضمان سرعة التنفيذ وثبات الترحيل
var adminHash = BCrypt.Net.BCrypt.HashPassword("Admin@123");
var customerHash = BCrypt.Net.BCrypt.HashPassword("Customer@123");

modelBuilder.Entity<User>().HasData(
    new User
    {
        Id = 10,
        FullName = "مدير النظام",
        Email = "admin@ministore.com",
        PasswordHash = adminHash,
        Role = "Admin",
        CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
    },
    new User
    {
        Id = 11,
        FullName = "سمير العميل",
        Email = "customer@ministore.com",
        PasswordHash = customerHash,
        Role = "Customer",
        CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
    }
);

        // تعبئة منتجات أولية (Seeding)
        modelBuilder.Entity<Product>().HasData(
            new Product
            {
                Id = 1,
                Name = "سماعة لاسلكية عازلة للضوضاء",
                Description = "سماعة رأس بلوتوث بصوت نقي وبطارية تدوم حتى 30 ساعة.",
                Price = 299.00m,
                ImageUrl = "https://images.unsplash.com/photo-1505740420928-5e560c06d30e?w=500&q=80",
                Stock = 15,
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new Product
            {
                Id = 2,
                Name = "ساعة ذكية رياضية",
                Description = "شاشة AMOLED مع تتبع النبض والأنشطة الرياضية ومقاومة للماء.",
                Price = 189.50m,
                ImageUrl = "https://images.unsplash.com/photo-1523275335684-37898b6baf30?w=500&q=80",
                Stock = 20,
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new Product
            {
                Id = 3,
                Name = "لوحة مفاتيح ميكانيكية RGB",
                Description = "مفاتيح Red Switch مريحة للكتابة مع إضاءة خلفية مخصصة.",
                Price = 249.00m,
                ImageUrl = "https://images.unsplash.com/photo-1587829741301-dc798b83add3?w=500&q=80",
                Stock = 10,
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new Product
            {
                Id = 4,
                Name = "ماوس ألعاب لاسلكي خفيف",
                Description = "مستشعر دقيق 26K DPI مع وزن فائق الخفة وشحن سريع.",
                Price = 149.00m,
                ImageUrl = "https://images.unsplash.com/photo-1527864550417-7fd91fc51a46?w=500&q=80",
                Stock = 25,
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            }
        );
    }
}