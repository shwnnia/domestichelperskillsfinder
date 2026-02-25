namespace DomesticHelperSkillsFinder.Models.ViewModels
{
    public class AdminDashboardViewModel
    {
        public string? AdminName { get; set; }

        public int TotalHelpers { get; set; }
        public int TotalEmployers { get; set; }
        public int TotalSkills { get; set; }
        
        public int ActiveMatches { get; set; } // Idinagdag para sa dynamic count
       
        public List<RecentHelperVM> RecentHelpers { get; set; } = new();

        public List<string> SkillLabels { get; set; } = new();
        public List<int> SkillCounts { get; set; } = new();

        public List<HelperListVM> Helpers { get; set; } = new();

    }

    public class RecentHelperVM
    {
        public string? FullName { get; set; }
        public string? Skills { get; set; }
    }
    public class HelperListVM
    {
        public string Id { get; set; } = "";
        public string FullName { get; set; } = "";
        public string Email { get; set; } = "";
        public string Skills { get; set; } = "";

        public string ProfileImage { get; set; } = "dhdefault.png";
    }








}