using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using StudentBookCorner.Models;
namespace StudentBookCorner.Controllers;

public class AccountController : Controller
{
    private readonly BookContext db;
    private readonly PasswordHasher<Student> hasher = new();
    public AccountController(BookContext db) { this.db = db; }

    public IActionResult Signup() => View();

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Signup(SignupForm form)
    {
        if (!ModelState.IsValid) return View(form);
        string email = form.Email.Trim().ToLowerInvariant();
        if (db.Students.Any(s => s.Email == email))
        {
            ModelState.AddModelError("Email", "This email is already registered.");
            return View(form);
        }
        var student = new Student { Name = form.Name.Trim(), Email = email };
        student.PasswordHash = hasher.HashPassword(student, form.Password);
        db.Students.Add(student);
        db.SaveChanges();
        TempData["Message"] = "Account created. Please log in.";
        return RedirectToAction("Login");
    }

    public IActionResult Login() => View();

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Login(LoginForm form)
    {
        if (!ModelState.IsValid) return View(form);
        string email = form.Email.Trim().ToLowerInvariant();
        var student = db.Students.FirstOrDefault(s => s.Email == email);
        if (student == null || hasher.VerifyHashedPassword(student, student.PasswordHash, form.Password) == PasswordVerificationResult.Failed)
        {
            ModelState.AddModelError("", "Incorrect email or password.");
            return View(form);
        }
        HttpContext.Session.Clear();
        HttpContext.Session.SetInt32("StudentId", student.Id);
        HttpContext.Session.SetString("StudentName", student.Name);
        return RedirectToAction("Index", "Books");
    }

    public IActionResult Index()
    {
        ViewBag.StudentName = HttpContext.Session.GetString("StudentName");
        ViewBag.PreferredSubject = Request.Cookies["PreferredSubject"];
        return View();
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Preference(string subject)
    {
        string[] allowed = { "All", "Programming", "Business", "Mathematics", "Other" };
        if (allowed.Contains(subject))
        {
            Response.Cookies.Append("PreferredSubject", subject, new CookieOptions
            {
                Expires = DateTimeOffset.UtcNow.AddDays(15),
                HttpOnly = true,
                Secure = Request.IsHttps,
                SameSite = SameSiteMode.Strict
            });
        }
        return RedirectToAction("Index");
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult ClearPreference()
    {
        Response.Cookies.Delete("PreferredSubject");
        return RedirectToAction("Index");
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Index", "Home");
    }
}
