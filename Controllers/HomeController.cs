// COMMIT: no crash if email or phone empty
using EmanApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace EmanApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly IMemberRepository _repo;
        public HomeController(IMemberRepository repo) => _repo = repo;

        public IActionResult Index() => View();
        public IActionResult Fees() => View();

        [HttpGet]
        public IActionResult Join() => View(new Member());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Join(Member member)
        {
            if (_repo.FindByEmail(member.Email) != null)
                ModelState.AddModelError(nameof(member.Email), "Email already exists.");
            if (_repo.FindByPhone(member.Phone) != null)
                ModelState.AddModelError(nameof(member.Phone), "Phone already exists.");

            if (!ModelState.IsValid) return View(member);

            if (member.MembershipType == MembershipType.Yearly)
                member.YearlyDiscount = Random.Shared.Next(1, 101);

            _repo.AddMember(member);

            TempData["SignupNumber"] = _repo.Count();
            TempData["MemberName"] = member.Name;
            TempData["MembershipType"] = member.MembershipType.ToString();
            TempData["Discount"] = member.YearlyDiscount;

            return RedirectToAction("ThankYou");
        }

        public IActionResult ThankYou() => View();
    }
}

