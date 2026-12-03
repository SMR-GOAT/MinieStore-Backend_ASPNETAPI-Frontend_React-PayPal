using System.Text;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using MiniStore.Api.Data;
using MiniStore.Api.Services;
using MiniStore.Api.Validators;

var builder = WebApplication.CreateBuilder(args);

// 1. تسجيل Controllers و FluentValidation
builder.Services.AddControllers();
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<RegisterRequestValidator>();

// 2. تسجيل قاعدة البيانات (SQL Server)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 3. تسجيل إعدادات Mapster
MappingConfig.RegisterMappings();

// 4. تسجيل خدمات التطبيق (Dependency Injection)
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddHttpClient<IPayPalService, PayPalService>();

// 5. إعداد CORS (مهم جداً لدعم React مع إرسال الـ Cookies)
builder.Services.AddCors(options =>
{
    options.AddPolicy("ReactAppPolicy", policy =>
    {
        policy.WithOrigins("http://localhost:5173") // منفذ Vite الافتراضي
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials(); // ضروري جداً لتبادل الـ HttpOnly Cookie
    });
});

// 6. إعداد المصادقة باستخدام JWT Bearer
var jwtSettings = builder.Configuration.GetSection("JwtSettings");
var secretKey = Encoding.UTF8.GetBytes(jwtSettings["Secret"]!);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false; // للتطوير المحلي
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(secretKey),
        ValidateIssuer = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidateAudience = true,
        ValidAudience = jwtSettings["Audience"],
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero // إلغاء التأخير الزمني الافتراضي (5 دقائق) لتدقيق دقيق لانتهاء التوكن
    };
});

builder.Services.AddAuthorization();

// 7. إعداد توثيق Swagger مع دعم تجربة الـ JWT
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "MiniStore API", Version = "v1" });

    // إضافة زر Authorize لإدخال Bearer Token في Swagger
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "أدخل التوكن بصيغة: Bearer {your token}",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});


var app = builder.Build();

// ==========================================
// تشغيل الـ Migration تلقائياً عند الإقلاع
// ==========================================
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<AppDbContext>();
        
        // يطبق أي ترحيل جديد معلق على قاعدة البيانات مباشرة
        await context.Database.MigrateAsync();
        
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("--> Database Migrations applied successfully.");
        Console.ResetColor();
    }
    catch (Exception ex)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"--> An error occurred while migrating the database: {ex.Message}");
        Console.ResetColor();
        // اختياري: رمي الخطأ لإيقاف السيرفر إذا كانت القاعدة ضرورية للإقلاع
        // throw;
    }
}

// بيئة التطوير و Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("ReactAppPolicy");
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();