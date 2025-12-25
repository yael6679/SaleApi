using System.ComponentModel.DataAnnotations;

namespace SaleApi.Models
{
    public class Order
    {
        public int Id { get; set; }
        [Required]
        public int UserId { get; set; }
        public User User { get; set; } = null!;
        [Required]
        public int GiftId { get; set; }
        public Gift Gift { get; set; } = null!;

        public bool Win { get; set; } = false;
    }
}
