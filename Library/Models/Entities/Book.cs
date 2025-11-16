using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Library.Models.Entities
{
    public class Book
    {
        public int BookId { get; set; }

        public string Title { get; set; } = null!;
        public string Author { get; set; } = null!;
        public string? Description { get; set; }

        public DateTime PublicationDate { get; set; }
        
        public int CategoryId { get; set; }
        public Category? Category { get; set; }
        
        public int PublisherId { get; set; }
        public Publisher? Publisher { get; set; }

        public bool IsAvailable { get; set; } = true;
    }

}