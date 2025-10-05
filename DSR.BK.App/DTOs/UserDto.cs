
using System.ComponentModel.DataAnnotations;

namespace DSR.BK.App.DTOs
{
    public class UserDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string Pincode { get; set; } = string.Empty;
        public string Photo { get; set; } = string.Empty;

        [Range(0, 2, ErrorMessage = "UserTypeId must be 0 (Admin), 1 (Client), 2 (Client_Staff)")]
        public int UserTypeId { get; set; }
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
