using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LibraryMVC.Data;
using LibraryMVC.Models;
using System;
using System.Linq;

namespace LibraryMVC.Controllers
{
    public class BooksController : Controller
    {
        private readonly LibraryContext _context;
        public BooksController(LibraryContext context) => _context = context;

        // Display all books
        public IActionResult Index()
        {
            var model = new BookIndexViewModel
            {
                Books = _context.Books.Include(b => b.BookIssues).ToList(),
                Students = _context.Students.ToList()
            };

            return View(model); 
        }




        // Show create book form
        public IActionResult Create() => View();

        // Add new book
        [HttpPost]
        public IActionResult Create(Book book)
        {
            if (ModelState.IsValid)
            {
                _context.Books.Add(book);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(book);
        }

        [HttpPost]
        public IActionResult Issue(int bookId, int studentId)
        {
            var book = _context.Books.Find(bookId);
            var student = _context.Students.Find(studentId);

            if (book == null || student == null)
                return NotFound("Book or Student not found");

            var issue = new BookIssue
            {
                BookId = bookId,
                StudentId = studentId,
                IssueDate = DateTime.UtcNow 
            };

            book.IsIssued = true;

            _context.BookIssues.Add(issue);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }



        // Return book
        public IActionResult Return(int bookId)
        {
            var issue = _context.BookIssues
                .Include(i => i.Book)
                .FirstOrDefault(i => i.BookId == bookId && i.ReturnDate == null);

            if (issue == null)
                return NotFound("Issue record not found");

            issue.ReturnDate = DateTime.UtcNow;  
            issue.Book.IsIssued = false;

            _context.SaveChanges();

            return RedirectToAction("Index");
        }

    }
}
