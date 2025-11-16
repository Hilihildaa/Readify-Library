namespace Library.DTOs
{
    public class LibrarianDto
    {
        public int LibrarianId { get; set; }   
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public string UserName { get; set; } = null!;
        public string Role { get; set; } = null!;
        public DateTime EmploymentDate { get; set; }   
    }
}