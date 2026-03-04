using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.DataAccess.Entities
{
    public class User
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [StringLength(50,MinimumLength =4,ErrorMessage ="Name Must be int 4-50 Length")]
        public string? Username { get; set; }
        [Required]
        public string? PasswordHash { get; set; }
        [Required]
        public string? Role { get; set; } 


        public ICollection<BorrowRecord> BorrowRecords { get; set; } = new List<BorrowRecord>();    

    }
}
