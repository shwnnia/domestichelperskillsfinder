using AspNetCoreGeneratedDocument;
using DomesticHelperSkillsFinder.Data;
using DomesticHelperSkillsFinder.Models;
using DomesticHelperSkillsFinder.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DomesticHelperSkillsFinder.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public AdminController(ApplicationDbContext context,
                               UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Dashboard()
        {
            var admin = await _userManager.GetUserAsync(User);

            var helpers = await _userManager.GetUsersInRoleAsync("Helper");
            var employers = await _userManager.GetUsersInRoleAsync("Employer");

            var recentHelpers = await _context.Users
                .Where(u => helpers.Select(h => h.Id).Contains(u.Id))
                .OrderByDescending(u => u.Id)
                .Take(5)
                .Select(u => new RecentHelperVM
                {
                    FullName = (u.FirstName ?? "") + " " + (u.LastName ?? ""),
                    Skills = string.Join(", ",
                        _context.UserSkills
                            .Where(s => s.UserId == u.Id)
                            .Select(s => s.SkillName))
                })
                .ToListAsync();

            var model = new AdminDashboardViewModel
            {
                AdminName = admin == null
                    ? "Admin"
                    : (admin.FirstName ?? "") + " " + (admin.LastName ?? ""),

                TotalHelpers = helpers.Count,
                TotalEmployers = employers.Count,
                TotalSkills = await _context.UserSkills.CountAsync(),

                RecentHelpers = recentHelpers,

                SkillLabels = await _context.UserSkills
                    .GroupBy(s => s.SkillName)
                    .Select(g => g.Key)
                    .ToListAsync(),

                SkillCounts = await _context.UserSkills
                    .GroupBy(s => s.SkillName)
                    .Select(g => g.Count())
                    .ToListAsync()
            };

            return View(model);
     
        }



        [HttpGet]
        public async Task<IActionResult> SearchUsers(string term)
        {
            if (string.IsNullOrWhiteSpace(term))
                return Json(new List<object>());

            var users = await _context.Users
                .Where(u =>
                    ((u.FirstName ?? "").Contains(term)) ||
                    ((u.LastName ?? "").Contains(term)) ||
                    ((u.Email ?? "").Contains(term))
                )
                .Select(u => new
                {
                    id = u.Id,
                    name = (u.FirstName ?? "") + " " + (u.LastName ?? ""),
                    email = u.Email ?? ""
                })
                .Take(5)
                .ToListAsync();

            return Json(users);
        }

        public async Task<IActionResult> ManageHelpers()
        {
            var helpers = await _userManager.GetUsersInRoleAsync("Helper");

            var model = new AdminDashboardViewModel
            {
                Helpers = helpers.Select(h => new HelperListVM
                {
                    Id = h.Id,
                    FullName = (h.FirstName ?? "") + " " + (h.LastName ?? ""),
                    Email = h.Email ?? "",
                    Skills = string.Join(", ",
                        _context.UserSkills
                            .Where(s => s.UserId == h.Id)
                            .Select(s => s.SkillName)),

                    // Add ProfileImage
                    ProfileImage = string.IsNullOrEmpty(h.ProfileImage) ? "default.png" : h.ProfileImage
                }).ToList()
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteHelper(string id)
        {
            var user = await _userManager.FindByIdAsync(id);

            if (user == null)
                return NotFound();

            // remove related skills first (important)
            var skills = _context.UserSkills.Where(s => s.UserId == id);
            _context.UserSkills.RemoveRange(skills);
            await _context.SaveChangesAsync();

            // delete user from AspNetUsers table
            await _userManager.DeleteAsync(user);

            return RedirectToAction(nameof(ManageHelpers));
        }

























    }
}