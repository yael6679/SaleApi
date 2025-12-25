using System.ComponentModel.DataAnnotations.Schema;

namespace SaleApi.Models
{
    public class Winner
    {
        public int Id { get; set; }

        [ForeignKey(nameof(User))]
        public int UserId { get; set; }
        public User User { get; set; } = null!;

        [ForeignKey(nameof(Gift))]
        public int GiftId { get; set; }
        public Gift Gift { get; set; } = null!;
    }
}
