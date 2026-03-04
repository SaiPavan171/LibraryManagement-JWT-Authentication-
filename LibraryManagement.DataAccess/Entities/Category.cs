using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.DataAccess.Entities
{
    public class Category
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [StringLength(50, MinimumLength = 4, ErrorMessage = "Description must be in 4-50")]
        public string? Name { get; set; } 

        public ICollection<Book> Books { get; set; } = new List<Book>();
    }
}
