using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Library.Models.Entities
{
    public class Category
    {
        [Key]
        public int CategoryId { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = null!;

        public string? Description { get; set; }

        public ICollection<Book> Books { get; set; } = new List<Book>();
    }
}