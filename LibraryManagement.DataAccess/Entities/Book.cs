using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.DataAccess.Entities
{
    public class Book
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [StringLength(100, MinimumLength = 4, ErrorMessage = "Description must be in 4-100")]
        public string? Title { get; set; } 
        [Required]
        [StringLength(500,MinimumLength =4,ErrorMessage ="Description must be in 4-500")]
        public string? Description { get; set; }
     



        public int CategoryId { get; set; }
        public Category? Category { get; set; }


        public ICollection<BorrowRecord> BorrowRecords { get; set; } = new List<BorrowRecord>();
    }
}
