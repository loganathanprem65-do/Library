using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LibraryMVC.Data;
using LibraryMVC.Models;
using System;
using System.Linq;

namespace LibraryMVC.Controllers
{
    public class BookIssuesController : Controller
    {
        private readonly LibraryContext _context;
        public BookIssuesController(LibraryContext context) => _context = context;

        public IActionResult Index()
        {
            var issues = _context.BookIssues
                                 .Include(b => b.Book)
                                 .Include(s => s.Student)
                                 .ToList();
            return View(issues);
        }

        public IActionResult Issue()
        {
            ViewBag.Books = _context.Books.Where(b => !b.IsIssued).ToList();
            ViewBag.Students = _context.Students.ToList();
            return View();
        }

        [HttpPost]
        public IActionResult Issue(int bookId, int studentId)
        {
            var book = _context.Books.Find(bookId);
            if (book == null || book.IsIssued) return BadRequest("Book not available.");

            var issue = new BookIssue
            {
                BookId = bookId,
                StudentId = studentId,
                IssueDate = DateTime.Now
            };

            book.IsIssued = true;
            _context.BookIssues.Add(issue);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        public IActionResult Return(int bookId)
        {
            var issue = _context.BookIssues
                                .Include(i => i.Book)
                                .FirstOrDefault(i => i.BookId == bookId && i.ReturnDate == null);
            if (issue == null) return NotFound();

            issue.ReturnDate = DateTime.Now;
            issue.Book.IsIssued = false;
            _context.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}
