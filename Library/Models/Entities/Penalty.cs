using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Library.Models.Entities
{
    public class Penalty
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public decimal Amount { get; set; }

        public string? Reason { get; set; }

        public DateTime IssuedDate { get; set; } = DateTime.Now;

        public bool IsPaid { get; set; } = false;

       
        [ForeignKey("Borrow")]
        public int BorrowId { get; set; }

        public Borrow Borrow { get; set; } = new Borrow();
    }
}