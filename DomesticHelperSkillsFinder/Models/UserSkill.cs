namespace DomesticHelperSkillsFinder.Models
{
    public class UserSkill
    {
        public int Id { get; set; }

        // Name of the skill (non-nullable)
        public string SkillName { get; set; } = string.Empty;

        // Foreign Key linking to ApplicationUser
        public string UserId { get; set; } = string.Empty;

        // Navigation property: the user this skill belongs to
        public ApplicationUser? User { get; set; }
    }
}