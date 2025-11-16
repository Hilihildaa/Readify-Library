using System.ComponentModel.DataAnnotations;

namespace Library.Models.Entities
{
    public abstract class Person
    {
        [Required, MaxLength(100)]
            public string FirstName { get; set; } = string.Empty;

        [MaxLength(100)]
        public string LastName { get; set; } = string.Empty;

        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Phone, MaxLength(15)]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required, MaxLength(255)]
        public string Password { get; set; } = string.Empty;
    }
}