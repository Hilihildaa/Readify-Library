using System;
using Library.DTOs;
public class BorrowDto
{
    public int BorrowId { get; set; }
    public int MemberId { get; set; }
    public int BookId { get; set; }
    public DateTime BorrowDate { get; set; }
    public DateTime? ReturnDate { get; set; }
    public DateTime DueDate { get; set; }

    public bool IsReturned { get; set; }

}