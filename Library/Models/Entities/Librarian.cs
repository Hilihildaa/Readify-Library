using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Library.Models.Entities
{
    public class Librarian
    {
        public int LibrarianId { get; set; }
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public string Password { get; set; } = null!;
        public string UserName { get; set; } = null!;
        public string Role { get; set; } = null!;
        public DateTime EmploymentDate { get; set; }

        public ICollection<Borrow>? Borrows { get; set; }
    }

}