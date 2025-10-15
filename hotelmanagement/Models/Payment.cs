using System;
using System.ComponentModel.DataAnnotations;

namespace hotelmanagement.Models
{
    public class Payment
    {
        [Key]
        public int PaymentId { get; set; }

        [Required]
        public int BookingId { get; set; }

        public decimal Amount { get; set; }
        public DateTime PaymentDate { get; set; }
        public string Method { get; set; } // Cash / Card / UPI
    }
}
