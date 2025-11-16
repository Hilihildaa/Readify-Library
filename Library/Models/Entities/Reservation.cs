using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Library.Models.Entities
{
    public class Reservation
    {
        [Key]
        public int ReservationId { get; set; }

        [Required]
        public int MemberId { get; set; }
        public Member Member { get; set; } = null!;

        [Required]
        public int BookId { get; set; }
        public Book Book { get; set; } = null!;

        [Required]
        public DateTime ReservationDate { get; set; } = DateTime.Now;

        public DateTime? ExpirationDate { get; set; }

        public bool IsActive { get; set; } = true;
    }
}