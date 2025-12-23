using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using OnlineStore.Services;

namespace OnlineStore.Pages.Cart
{
    public class IndexModel : PageModel
    {
        private readonly CartService _cartService;

        public List<CartItemViewModel> CartItems { get; set; } = new();
        public decimal TotalAmount { get; set; }

        public IndexModel(CartService cartService)
        {
            _cartService = cartService;
        }

        public async Task OnGetAsync()
        {
            await LoadCartData();
        }

        public async Task<IActionResult> OnPostRemoveAsync(int id)
        {
            await _cartService.RemoveFromCartAsync(id);
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostUpdateAsync(int id, int quantity)
        {
            await _cartService.UpdateQuantityAsync(id, quantity);
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostClearAsync()
        {
            await _cartService.ClearCartAsync();
            return RedirectToPage();
        }

        private async Task LoadCartData()
        {
            var items = await _cartService.GetCartItemsAsync();

            CartItems = items.Select(item => new CartItemViewModel
            {
                Id = item.Id,
                ProductName = item.Product?.Name ?? "Неизвестный товар",
                Price = item.Product?.Price ?? 0,
                Quantity = item.Quantity,
                Total = (item.Product?.Price ?? 0) * item.Quantity
            }).ToList();

            TotalAmount = await _cartService.GetTotalAmountAsync();
        }
    }

    public class CartItemViewModel
    {
        public int Id { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public decimal Total { get; set; }
    }
}