using Microsoft.EntityFrameworkCore;
using MUSICNOW.Models;
namespace MUSICNOW.Models
{
    public static class SeedData
    {
        public static void EnsurePopulated(IApplicationBuilder app)
        {
            MusicDbContext context = app.ApplicationServices
                    .CreateScope().ServiceProvider.GetRequiredService<MusicDbContext>();
            if (context.Database.GetPendingMigrations().Any())
            {
                context.Database.Migrate();
            }

            // Remove all existing products
            if (context.Products.Any())
            {
                context.Products.RemoveRange(context.Products);
                context.SaveChanges();
            }

            // Add new products
            context.Products.AddRange(
                new Product
                {
                    Name = "Cứ đổ tại cơn mưa",
                    Description = "Phương Ly, Vũ Phạm Diễm My, 52Hz, Orange",
                    Category = "Ballad",
                    Price = 275
                },
                new Product
                {
                    Name = "Anh là người xứng đáng cô đơn",
                    Description = "Vũ Cát Tường, Ngô Kiến Huy, Khôi Vũ - ft Negav, Karik",
                    Category = "Ballad",
                    Price = 48.95m
                },
                new Product
                {
                    Name = "Ngạo Nghễ",
                    Description = "Issac, Anh Tú Atus - ft Rhyder, HurryKang",
                    Category = "Pop Music",
                    Price = 19.50m
                },
                new Product
                {
                    Name = "Sao Hạng A",
                    Description = "Dương Domic, Song Luân, JSOL ft Hiếu Thứ Hai",
                    Category = "Pop Music",
                    Price = 34.95m
                },
                new Product
                {
                    Name = "Walk",
                    Description = "Issac, Hiếu Thứ Hai, Pháp Kiều, Negav, HurryKang",
                    Category = "Pop Music",
                    Price = 79500
                },
                new Product
                {
                    Name = "Faded",
                    Description = "Alan Walker",
                    Category = "EDM",
                    Price = 16
                },
                new Product
                {
                    Name = "Spectre",
                    Description = "Alan Walker",
                    Category = "EDM",
                    Price = 29.95m
                },
                new Product
                {
                    Name = "Fly Away",  
                    Description = "FatRat",
                    Category = "EDM",
                    Price = 75
                },
                new Product
                {
                    Name = "Alone",
                    Description = "Marsh Mellow",
                    Category = "EDM",
                    Price = 1200
                }
            );
            context.SaveChanges();
        }
    }
}

