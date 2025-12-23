using System.ComponentModel.DataAnnotations;

namespace OnlineStore.Models
{
    public class CartItem
    {
        public int Id { get; set; } 
        [Required]
        public int ProductId { get; set; }
        public Product? Product { get; set; }

        [Required]
        [Range(1, 100)]
        public int Quantity { get; set; } = 1;

        // для неавторизованных пользователей 
        public string? SessionId { get; set; }

        // для авторизованных пользователей 
        public string? UserId { get; set; }

        public DateTime AddedDate { get; set; } = DateTime.Now;

    }
}
