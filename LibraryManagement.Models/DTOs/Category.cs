using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace LibraryManagement.Models.DTOs
{
    public class CategoryCreate
    {
       
        [Required]
        [StringLength(50, MinimumLength = 4, ErrorMessage = "Description must be in 4-50")]
        public string? Name { get; set; }

    }
    public class CategoryResponse
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [StringLength(50, MinimumLength = 4, ErrorMessage = "Description must be in 4-50")]
        public string? Name { get; set; }

    }
    public class CategoryUpdate
    {

        [Required]
        [StringLength(50, MinimumLength = 4, ErrorMessage = "Description must be in 4-50")]
        public string? Name { get; set; }

    }
}
