using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using OnlineStore.Data;
using OnlineStore.Models;

namespace OnlineStore.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        // Свойтсва для хранения данных
        public List<Product> FeaturedProducts { get; set; } = new();
        public List<Category> Categories { get; set; } = new();

        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task OnGetAsync()
        {
            // Загружаем категории
            Categories = await _context.Categories.ToListAsync();
            // Загружаем товары
            FeaturedProducts = await _context.Products
                .Include(p => p.Category) // загружаем категории товаров
                .Take(6)
                .ToListAsync();

        }
    }
}
