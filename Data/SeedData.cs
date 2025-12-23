using Microsoft.EntityFrameworkCore;
using OnlineStore.Models;

namespace OnlineStore.Data
{
    public static class SeedData
    {
        public static async Task Initialize(ApplicationDbContext context)  // ← ТОЛЬКО context!
        {
            // 1. Создаем БД если нет
            await context.Database.EnsureCreatedAsync();

            // 2. Добавляем категории если их нет
            if (!context.Categories.Any())
            {
                var categories = new[]
                {
                    new Category { Name = "Смартфоны" },
                    new Category { Name = "Ноутбуки" },
                    new Category { Name = "Наушники" },
                    new Category { Name = "Аксессуары" }
                };

                await context.Categories.AddRangeAsync(categories);
                await context.SaveChangesAsync();
                Console.WriteLine("✅ Категории добавлены");
            }

            // 3. Добавляем товары если их нет
            if (!context.Products.Any())
            {
                // Получаем категории
                var smartphones = await context.Categories.FirstAsync(c => c.Name == "Смартфоны");
                var laptops = await context.Categories.FirstAsync(c => c.Name == "Ноутбуки");
                var headphones = await context.Categories.FirstAsync(c => c.Name == "Наушники");
                var accessories = await context.Categories.FirstAsync(c => c.Name == "Аксессуары");

                var products = new[]
                {
                    // Смартфоны
                    new Product
                    {
                        Name = "iPhone 15",
                        Description = "Новый смартфон Apple",
                        Price = 89999,
                        ImageUrl = "https://picsum.photos/300/200?random=1",
                        CategoryId = smartphones.Id,
                        StockQuantity = 25
                    },
                    new Product
                    {
                        Name = "Samsung Galaxy S24",
                        Description = "Флагман Samsung",
                        Price = 79999,
                        ImageUrl = "https://picsum.photos/300/200?random=2",
                        CategoryId = smartphones.Id,
                        StockQuantity = 30
                    },
                    
                    // Ноутбуки
                    new Product
                    {
                        Name = "MacBook Pro M3",
                        Description = "Мощный ноутбук для работы",
                        Price = 189999,
                        ImageUrl = "https://picsum.photos/300/200?random=3",
                        CategoryId = laptops.Id,
                        StockQuantity = 15
                    },
                    
                    // Наушники
                    new Product
                    {
                        Name = "AirPods Pro",
                        Description = "Беспроводные наушники",
                        Price = 24999,
                        ImageUrl = "https://picsum.photos/300/200?random=4",
                        CategoryId = headphones.Id,
                        StockQuantity = 50
                    },
                    
                    // Аксессуары
                    new Product
                    {
                        Name = "Чехол для iPhone",
                        Description = "Защитный чехол",
                        Price = 1999,
                        ImageUrl = "https://picsum.photos/300/200?random=5",
                        CategoryId = accessories.Id,
                        StockQuantity = 100
                    }
                };

                await context.Products.AddRangeAsync(products);
                await context.SaveChangesAsync();
                Console.WriteLine("✅ Товары добавлены");
            }
        }
    }
}