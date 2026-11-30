using Microsoft.AspNetCore.Mvc;
using StudentBookCorner.Models;
namespace StudentBookCorner.Controllers;

public class BooksController : Controller
{
    private readonly BookContext db;
    public BooksController(BookContext db) { this.db = db; }
    private int? StudentId => HttpContext.Session.GetInt32("StudentId");

    public IActionResult Index(string? search, string? subject)
    {
        var books = db.Books.AsQueryable();
        subject ??= Request.Cookies["PreferredSubject"] ?? "All";
        if (!string.IsNullOrWhiteSpace(search))
        {
            string term = search.Trim().ToLower();
            books = books.Where(b => b.Title.ToLower().Contains(term) || b.Author.ToLower().Contains(term));
        }
        if (subject != "All") books = books.Where(b => b.Subject == subject);
        ViewBag.Search = search;
        ViewBag.Subject = subject;
        return View(books.OrderBy(b => b.Title).ToList());
    }

    public IActionResult Details(int id)
    {
        var book = db.Books.Find(id);
        if (book == null) return NotFound();
        return View(book);
    }

    public IActionResult Create()
    {
        if (StudentId == null) return RedirectToAction("Login", "Account");
        return View(new Book());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Create([Bind("Title,Author,Subject,Price")] Book book)
    {
        if (StudentId == null) return RedirectToAction("Login", "Account");
        if (!ModelState.IsValid) return View(book);
        book.OwnerId = StudentId.Value;
        db.Books.Add(book);
        db.SaveChanges();
        return RedirectToAction("Index", new { subject = "All" });
    }

    public IActionResult Edit(int id)
    {
        if (StudentId == null) return RedirectToAction("Login", "Account");
        var book = db.Books.Find(id);
        if (book == null || book.OwnerId != StudentId) return NotFound();
        return View(book);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Edit(int id, [Bind("Title,Author,Subject,Price")] Book input)
    {
        if (StudentId == null) return RedirectToAction("Login", "Account");
        var book = db.Books.Find(id);
        if (book == null || book.OwnerId != StudentId) return NotFound();
        if (!ModelState.IsValid)
        {
            input.Id = id;
            return View(input);
        }
        book.Title = input.Title;
        book.Author = input.Author;
        book.Subject = input.Subject;
        book.Price = input.Price;
        db.SaveChanges();
        return RedirectToAction("Index", new { subject = "All" });
    }

    public IActionResult Delete(int id)
    {
        if (StudentId == null) return RedirectToAction("Login", "Account");
        var book = db.Books.Find(id);
        if (book == null || book.OwnerId != StudentId) return NotFound();
        return View(book);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(int id)
    {
        if (StudentId == null) return RedirectToAction("Login", "Account");
        var book = db.Books.Find(id);
        if (book == null || book.OwnerId != StudentId) return NotFound();
        db.Books.Remove(book);
        db.SaveChanges();
        return RedirectToAction("Index", new { subject = "All" });
    }
}
