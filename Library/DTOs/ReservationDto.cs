using System;

namespace Library.DTOs
{
    public class ReservationDto
    {
        public int ReservationId { get; set; }
        public int MemberId { get; set; }
        public int BookId { get; set; }
        public DateTime ReservationDate { get; set; }
        public DateTime? ExpirationDate { get; set; }
        public bool IsActive { get; set; }
    }
}