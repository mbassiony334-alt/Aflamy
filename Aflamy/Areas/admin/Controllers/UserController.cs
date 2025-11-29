using Aflamy.Areas.admin.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Mapster;

namespace Aflamy.Areas.admin.Controllers
{
    [Area("admin")]
    public class UserController : Controller
    {
        private readonly UserManager<IdentityUser> _User;
        public UserController(UserManager<IdentityUser> User)
        {
            _User= User;
        }
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Register(Registervm u)
        {
            if (ModelState.IsValid)
            {
                //var user = new IdentityUser
                //{
                //    UserName = u.UserName,
                //    Email = u.Email
                //};
                IdentityUser user =u.Adapt<IdentityUser>();

                var result = await _User.CreateAsync(user, u.Password);
                if (result.Succeeded)
                {
                    // Optionally redirect or show success
                    return RedirectToAction("Register");
                }
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }
            return View(u);
        }
    }
}
