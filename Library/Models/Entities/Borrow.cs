using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Library.Models.Entities
{
    public class Borrow
    {
        [Key] public int BorrowId { get; set; }


        [ForeignKey("Book")] public int BookId { get; set; }
        public Book Book { get; set; } = null!;


        [ForeignKey("Member")] public int MemberId { get; set; }
        public Member Member { get; set; } = null!;
        
        public DateTime BorrowDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        
        public bool IsReturned { get; set; }

        public decimal PenaltyAmount { get; set; } = 0;
        public bool IsPaid { get; set; } = false;
        
        public int? ReaderId { get; set; }
        
        public bool IsActive => !IsReturned && DateTime.Now <= DueDate;
    }
}