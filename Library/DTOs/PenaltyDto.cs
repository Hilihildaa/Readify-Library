using System;

namespace Library.DTOs
{
    public class PenaltyDto
    {
        public int Id { get; set; }

        public decimal Amount { get; set; }

        public string Reason { get; set; } = string.Empty;

        public DateTime IssuedDate { get; set; }

        public bool IsPaid { get; set; }

        public int BorrowId { get; set; } 
    }
}