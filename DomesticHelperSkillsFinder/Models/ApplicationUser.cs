using Microsoft.AspNetCore.Identity;
using System.Collections.Generic;

namespace DomesticHelperSkillsFinder.Models
{
    public class ApplicationUser : IdentityUser
    {
        // User's first name (non-nullable)
        public string FirstName { get; set; } = string.Empty;

        // User's last name (non-nullable)
        public string LastName { get; set; } = string.Empty;
        public string? ProfileImage { get; set; }

        // Navigation property: one user → many skills
        public ICollection<UserSkill> Skills { get; set; } = new List<UserSkill>();

    }
}