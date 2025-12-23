using Microsoft.AspNetCore.Http;    
using Microsoft.EntityFrameworkCore;
using OnlineStore.Data;
using OnlineStore.Models;

namespace OnlineStore.Services
{
    public class CartService
    {
        private readonly ApplicationDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CartService(ApplicationDbContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        // Получить ID текущего пользователя/сессии
        private string GetCartId()
        {
            var userId = _httpContextAccessor.HttpContext?.User?.Identity?.Name;

            if (!string.IsNullOrEmpty(userId))
            {
                return userId; // авторизованный пользователь
            }

            var sessionId = _httpContextAccessor.HttpContext?.Session?.Id;
            return sessionId ?? Guid.NewGuid().ToString();
        }

        // Получить все товары в корзине
        public async Task<List<CartItem>> GetCartItemsAsync()
        {
            var cartId = GetCartId();
            var isUser = _httpContextAccessor.HttpContext?.User?.Identity?.IsAuthenticated ?? false;

            return await _context.CartItems
                .Include(ci => ci.Product)
                .ThenInclude(p => p.Category)
                .Where(ci => isUser ? ci.UserId == cartId : ci.SessionId == cartId)
                .ToListAsync();
        }

        // Добавить товар в корзину
        public async Task AddToCartAsync(int productId, int quantity = 1)
        {
            var cartId = GetCartId();
            var isUser = _httpContextAccessor.HttpContext?.User?.Identity?.IsAuthenticated ?? false;

            var existingItem = await _context.CartItems
                .FirstOrDefaultAsync(ci =>
                    ci.ProductId == productId &&
                    (isUser ? ci.UserId == cartId : ci.SessionId == cartId));

            if (existingItem != null)
            {
                // Увеличиваем количество если товар уже в корзине
                existingItem.Quantity += quantity;
            }
            else
            {
                // Добавляем новый товар
                var cartItem = new CartItem
                {
                    ProductId = productId,
                    Quantity = quantity,
                    AddedDate = DateTime.Now
                };

                if (isUser)
                {
                    cartItem.UserId = cartId;
                }
                else
                {
                    cartItem.SessionId = cartId;
                }

                _context.CartItems.Add(cartItem);
            }

            await _context.SaveChangesAsync();
        }

        // Удалить товар из корзины
        public async Task RemoveFromCartAsync(int cartItemId)
        {
            var cartItem = await _context.CartItems.FindAsync(cartItemId);
            if (cartItem != null)
            {
                _context.CartItems.Remove(cartItem);
                await _context.SaveChangesAsync();
            }
        }

        // Обновить количество товаров
        public async Task UpdateQuantityAsync(int cartItemId, int quantity)
        {
            if (quantity < 1) quantity = 1;

            var cartItem = await _context.CartItems.FindAsync(cartItemId); 
            if (cartItem != null)
            {
                cartItem.Quantity = quantity;
                await _context.SaveChangesAsync();
            }
        }

        // Очистить корзину
        public async Task ClearCartAsync()
        {
            var cartId = GetCartId();
            var isUser = _httpContextAccessor.HttpContext?.User?.Identity?.IsAuthenticated ?? false;

            var items = await _context.CartItems
                .Where(ci => isUser ? ci.UserId == cartId : ci.SessionId == cartId)
                .ToListAsync();

            if (items.Any())
            {
                _context.CartItems.RemoveRange(items);
                await _context.SaveChangesAsync();
            }
        }

        // Получить общую сумму корзины
        public async Task<decimal> GetTotalAmountAsync()
        {
            var items = await GetCartItemsAsync();

            decimal total = 0;
            foreach (var item in items)
            {
                if (item.Product != null)
                {
                    total += item.Product.Price * item.Quantity;
                }
            }

            return total;
        }

        // Получить количество товаров в корзине
        public async Task<int> GetCartItemsCountAsync()
        {
            var cartId = GetCartId();
            var isUser = _httpContextAccessor.HttpContext?.User?.Identity?.IsAuthenticated ?? false;

            var items = await _context.CartItems
                .Where(ci => isUser ? ci.UserId == cartId : ci.SessionId == cartId)
                .ToListAsync();

            return items.Sum(ci => ci.Quantity);
        }
    }
}