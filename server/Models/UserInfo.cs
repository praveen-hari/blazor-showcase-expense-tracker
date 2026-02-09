using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ExpenseTracker.Models
{
    public class UserInfo
    {
        [Key]
        public int UserId { get; set; }  // Primary key for EF Core
        
        [Required(ErrorMessage = "First name is required")]
        [StringLength(50, ErrorMessage = "First name cannot exceed 50 characters")]
        public string FirstName { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "Full name is required")]
        [StringLength(100, ErrorMessage = "Full name cannot exceed 100 characters")]
        public string FullName { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        [StringLength(100, ErrorMessage = "Email cannot exceed 100 characters")]
        public string Email { get; set; } = string.Empty;
        
        [StringLength(500, ErrorMessage = "Avatar URL cannot exceed 500 characters")]
        public string? AvatarUrl { get; set; }
        
        /// <summary>
        /// Gets the avatar URL or generates a default one based on the user's name
        /// </summary>
        [NotMapped]
        public string ProfilePicture => 
            !string.IsNullOrWhiteSpace(AvatarUrl) 
                ? AvatarUrl 
                : GenerateAvatarUrl();
        
        private string GenerateAvatarUrl()
        {
            // Use DiceBear Avatars API to generate consistent avatars based on name
            // Other options: initials, bottts, avataaars, micah, adventurer, etc.
            var seed = !string.IsNullOrWhiteSpace(FullName) ? FullName : "Default User";
            var style = DetermineAvatarStyle();
            return $"https://api.dicebear.com/7.x/{style}/svg?seed={Uri.EscapeDataString(seed)}&backgroundColor=b6e3f4,c0aede,d1d4f9&radius=50";
        }
        
        private string DetermineAvatarStyle()
        {
            // Determine style based on first name or use avataaars for human-like avatars
            // You can customize this logic to use different styles for different users
            return "avataaars"; // Human-like avatars (similar to your current image)
            // Other options: "personas", "big-smile", "lorelei", "micah", "adventurer"
        }
    }
}
