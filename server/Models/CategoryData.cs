using System.ComponentModel.DataAnnotations;

namespace ExpenseTracker.Models
{
    public class CategoryData
    {
        [Key]
        public int CategoryId { get; set; }  // Primary key for EF Core
        
        [Required(ErrorMessage = "Class is required")]
        [StringLength(100, ErrorMessage = "Class cannot exceed 100 characters")]
        public string Class { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "Category is required")]
        [StringLength(50, ErrorMessage = "Category cannot exceed 50 characters")]
        public string Category { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "ID is required")]
        [StringLength(50, ErrorMessage = "ID cannot exceed 50 characters")]
        public string Id { get; set; } = string.Empty;
    }
}
