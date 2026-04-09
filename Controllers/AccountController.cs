using Aleck.Data;
using Aleck.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.Linq;


namespace Aleck.Controllers
{
    public class AccountController : Controller
    {
        private AppDbContext _context;

        public AccountController(AppDbContext context)
        {
            _context = context;
        }
        [HttpPost]
        public IActionResult Register(User user)
        {
            if (ModelState.IsValid)
            {
                _context.Users.Add(user);
                _context.SaveChanges();

                return RedirectToAction("homescreen", "HomeScreen");
            }
            else
            {
                return RedirectToAction("Register", "HomeScreen");

            }
        }

        public IActionResult Login(String email, String password)
        {
            var user = _context.Users.FirstOrDefault(u => u.Email == email && u.Password == password);

            if (user != null)
            {
                HttpContext.Session.SetString("UserEmail", user.Email);

                return RedirectToAction("homescreen", "HomeScreen");
            }
            else
            {
                ViewBag.Error = "Email or password are incorrect";
                return RedirectToAction("Register", "HomeScreen");
            }
        }
    }
}
