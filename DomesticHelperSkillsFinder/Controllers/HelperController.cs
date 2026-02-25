using Microsoft.AspNetCore.Mvc;

namespace DomesticHelperSkillsFinder.Controllers
{
    public class HelperController : Controller
    {
        public IActionResult Dashboard()
        {
            return View();
        }
    }
}
