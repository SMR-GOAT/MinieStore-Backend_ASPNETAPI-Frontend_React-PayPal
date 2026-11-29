using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MiniStore.Api.Migrations
{
    /// <inheritdoc />
    public partial class SeedInitialProducts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "CreatedAt", "Description", "ImageUrl", "Name", "Price", "Stock" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "سماعة رأس بلوتوث بصوت نقي وبطارية تدوم حتى 30 ساعة.", "https://images.unsplash.com/photo-1505740420928-5e560c06d30e?w=500&q=80", "سماعة لاسلكية عازلة للضوضاء", 299.00m, 15 },
                    { 2, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "شاشة AMOLED مع تتبع النبض والأنشطة الرياضية ومقاومة للماء.", "https://images.unsplash.com/photo-1523275335684-37898b6baf30?w=500&q=80", "ساعة ذكية رياضية", 189.50m, 20 },
                    { 3, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "مفاتيح Red Switch مريحة للكتابة مع إضاءة خلفية مخصصة.", "https://images.unsplash.com/photo-1587829741301-dc798b83add3?w=500&q=80", "لوحة مفاتيح ميكانيكية RGB", 249.00m, 10 },
                    { 4, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "مستشعر دقيق 26K DPI مع وزن فائق الخفة وشحن سريع.", "https://images.unsplash.com/photo-1527864550417-7fd91fc51a46?w=500&q=80", "ماوس ألعاب لاسلكي خفيف", 149.00m, 25 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4);
        }
    }
}
