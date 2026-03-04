using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.Models.DTOs
{
    public class BookCreate
    {

        [Required]
        [StringLength(100, MinimumLength = 4, ErrorMessage = "Description must be in 4-100")]
        public string? Title { get; set; }
        [Required]
        [StringLength(500, MinimumLength = 4, ErrorMessage = "Description must be in 4-500")]
        public string? Description { get; set; }
        public int CategoryId { get; set; }
    }
}
