using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.DataAccess.Entities
{
    public class BorrowRecord
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public DateTime BorrowDate { get; set; }
        [Required]
        public DateTime? ReturnDate { get; set; }
        [Required]
        public bool IsReturned { get; set; }


        public int UserId { get; set; }
        public User? User { get; set; }


        public int BookId { get; set; }
        public Book? Book { get; set; }
    }
}
