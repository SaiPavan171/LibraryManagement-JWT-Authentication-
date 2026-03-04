using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.Models.DTOs
{
    public class BookResponse
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [StringLength(100, MinimumLength = 4, ErrorMessage = "Description must be in 4-100")]
        public string? Title { get; set; }
        [Required]
        [StringLength(500, MinimumLength = 4, ErrorMessage = "Description must be in 4-500")]
        public string? Description { get; set; }


        public string? CategoryName { get; set; }
    }
}
