using System;
using System.ComponentModel.DataAnnotations;

namespace ExpenseTracker.Models
{
    public class ExpenseData
    {
        [Key]
        [Required(ErrorMessage = "Unique ID is required")]
        [StringLength(20, ErrorMessage = "Unique ID cannot exceed 20 characters")]
        public string UniqueId { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "Date and time is required")]
        public DateTime DateTime { get; set; }
        
        [Required(ErrorMessage = "Category is required")]
        [StringLength(50, ErrorMessage = "Category cannot exceed 50 characters")]
        public string Category { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "Payment mode is required")]
        [StringLength(30, ErrorMessage = "Payment mode cannot exceed 30 characters")]
        public string PaymentMode { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "Transaction type is required")]
        [RegularExpression("^(Income|Expense)$", ErrorMessage = "Transaction type must be either 'Income' or 'Expense'")]
        public string TransactionType { get; set; } = string.Empty;
        
        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
        public string Description { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "Amount is required")]
        [Range(0, int.MaxValue, ErrorMessage = "Amount must be a positive number")]
        public int Amount { get; set; }
        
        [StringLength(10, ErrorMessage = "Month short cannot exceed 10 characters")]
        public string MonthShort { get; set; } = string.Empty;
        
        [StringLength(30, ErrorMessage = "Month full cannot exceed 30 characters")]
        public string MonthFull { get; set; } = string.Empty;
        
        [StringLength(50, ErrorMessage = "Formatted date cannot exceed 50 characters")]
        public string FormattedDate { get; set; } = string.Empty;
    }
}
