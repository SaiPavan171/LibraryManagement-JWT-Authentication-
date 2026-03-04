namespace LibraryManagement.Models.DTOs
{
    public class BorrowReturn
    {
        public int BookId { get; set; }
        public string? BookTitle { get; set; }
        public DateTime? BorrowDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public bool IsReturned { get; set; }

    }
}
