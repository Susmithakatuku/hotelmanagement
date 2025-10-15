using System.ComponentModel.DataAnnotations;

namespace hotelmanagement.Models
{
    public class Room
    {
        [Key]
        public int RoomId { get; set; }

        [Required]
        public string RoomType { get; set; }

        [Required]
        public decimal Price { get; set; }

        public string Status { get; set; } // Available / Booked
        public string Description { get; set; }
    }
}
