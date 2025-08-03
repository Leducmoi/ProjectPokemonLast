using Microsoft.AspNetCore.Identity;

namespace Create_database_for_Pokemon.Models
{
    public class User : IdentityUser
    {
        public string FullName { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? LastLoginAt { get; set; }
        public bool IsActive { get; set; } = true;
        public string CreatedBy { get; set; } = string.Empty;
    }

    public static class UserRoles
    {
        public const string Admin = "Admin";
        public const string DataEntry = "DataEntry";
    }
}