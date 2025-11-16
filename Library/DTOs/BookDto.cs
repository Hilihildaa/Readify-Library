public class BookDto
{
    public int BookId { get; set; }
    public string Title { get; set; } = null!;
    public string Author { get; set; } = null!;  

    public string? Description { get; set; }
    public DateTime PublicationDate { get; set; }
    public int CategoryId { get; set; }
    public int PublisherId { get; set; }
    public bool IsAvailable { get; set; } = true;
}