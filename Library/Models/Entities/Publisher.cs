using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Library.Models.Entities
{
    public class Publisher
    {
        [Key]
        public int PublisherId { get; set; }

        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = null!;

        public string? Address { get; set; }

        public string? PhoneNumber { get; set; }

        public ICollection<Book> Books { get; set; } = new List<Book>();
    }
}