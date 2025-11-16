namespace Library.DTOs
{
    public class PublisherDto
    {
        public int PublisherId { get; set; }
        public string Name { get; set; } = null!;
        public string? Address { get; set; }
        public string? PhoneNumber { get; set; }
    }
}