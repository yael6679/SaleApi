using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SaleApi.Models
{
    public class Bag
    {
        public int Id { get; set; }
         
        public int UserId { get; set; }
        public User User { get; set; } = null!;

        public int GiftId { get; set; }
        public Gift Gift { get; set; } = null!;
    }
}
