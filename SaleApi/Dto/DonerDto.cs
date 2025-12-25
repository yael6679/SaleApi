using SaleApi.Models;
using System.ComponentModel.DataAnnotations;

namespace SaleApi.Dto
{
    public class DonerDto
    {
        public class CreateDonerDto
        {
            internal DateTime CreatedAt;
            internal DateTime UpdatedAt;
            internal DateTime OrderDate;

            public string FirstName { get; set; }
            public string LastName { get; set; }
            [EmailAddress]
            public string EMail { get; set; }
        }
        public class NewGiftForDoner
        {
            public Gift DonerGift { get; set; }
        }

        public class DeleteDonerDto
        {
            [Required]
            public int Id { get; set; }
        }

        //UpdateDonerDto
        public class UpdateDonerDto
        {
            [Required]
            public int Id { get; set; }
            public string? FirstName { get; set; }
            public string? LastName { get; set; }
            [EmailAddress]
            public string? EMail { get; set; }
        }


    }
}
