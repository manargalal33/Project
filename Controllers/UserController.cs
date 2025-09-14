using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyProject.Models;
using MyProject.MyContext;

namespace MyProject.Controllers
{
    public class UserController : Controller
    {
        AppDbContext db = new AppDbContext();
        /*------------------------------------------------------------------*/
        // Register - GET
        //[HttpGet]
        //public IActionResult Register()
        //{
        //    return View();
        //}
        ///*------------------------------------------------------------------*/
        //// Register - POST
        //[HttpPost]
        //public IActionResult Register(User user)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        var existingUser = db.Users.FirstOrDefault(u => u.Email == user.Email);
        //        if (existingUser != null)
        //        {
        //            ModelState.AddModelError("Email", "Email already exists");
        //            return View(user);
        //        }
        //        db.Users.Add(user);
        //        db.SaveChanges();
        //        return RedirectToAction("Login");
        //    }
        //    return View(user);
        //}
        //[HttpGet]
        //public IActionResult Login()
        //{
        //    return View();
        //}
        ///*------------------------------------------------------------------*/
        //// Login - POST
        //[HttpPost]
        //public IActionResult Login(string email, string password)
        //{
        //    if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
        //    {
        //        ModelState.AddModelError("", "Email and Password are required");
        //        return View();
        //    }
        //    var user = db.Users.FirstOrDefault(u => u.Email == email && u.Password == password);
        //    if (user == null)
        //    {
        //        ModelState.AddModelError("", "Invalid login attempt");
        //        return View();
        //    }
        //   
        //    return RedirectToAction("Index", "Product");
        //}
        //
        //
        //------------------
        //    public IActionResult Register()
        //    {
        //        return View();
        //    }
        //    // POST: User/Register
        //    [HttpPost]
        //    [ValidateAntiForgeryToken]
        //    public IActionResult Register(User user)
        //    {
        //        if (ModelState.IsValid)
        //        {

        //            var existingUser = db.Users.FirstOrDefault(u => u.Email == user.Email);
        //            if (existingUser != null)
        //            {
        //                ModelState.AddModelError("Email", "Email already exists");
        //                return View(user);
        //            }
        //            db.Users.Add(user);
        //            db.SaveChanges();

        //            return RedirectToAction("Login");
        //        }
        //        return View(user);

        //} 
      ///////  //-----
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(User user)
        {
            if (ModelState.IsValid)
            {
                db.Users.Add(user);
                db.SaveChanges();
             
                return RedirectToAction("Login");
            }
            return View(user);
        }
        //
        //
        //----
        //public IActionResult Login()
        //{
        //    return View();
        //}
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public IActionResult Login(string email, string password)
        //{
        //    var user = db.Users.FirstOrDefault(u => u.Email == email && u.Password == password);
        //    if (user != null)
        //    {

        //        return RedirectToAction("Index", "Product");
        //    }
        //    ModelState.AddModelError("", "Invalid email or password");
        //    return View();
        //}
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string email, string password)
        {
            var user = db.Users
                .FirstOrDefault(u => u.Email == email && u.Password == password);

            if (user != null)
            {
                
                return RedirectToAction("Index", "Product");
            }

            ViewBag.Error = "Invalid email or password";
            return View();
        }

    }

}


    //// POST:Login
    //[HttpPost]
    //public IActionResult Login(string email, string password)
    //{
    //    if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
    //    {
    //        ModelState.AddModelError("", "Email and Password are required");
    //        return View();
    //    }
    //    var user = db.Users.FirstOrDefault(u => u.Email == email && u.Password == password);
    //    if (user == null)
    //    {
    //        ModelState.AddModelError("", "Invalid Email or Password");
    //        return View();
    //    }

    //    return RedirectToAction("Index", "Product");
    //}


