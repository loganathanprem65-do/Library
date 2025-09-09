using Microsoft.AspNetCore.Mvc;
using LibraryMVC.Data;
using LibraryMVC.Models;
using System.Linq;

namespace LibraryMVC.Controllers
{
    public class StudentsController : Controller
    {
        private readonly LibraryContext _context;
        public StudentsController(LibraryContext context) => _context = context;

        public IActionResult Index()
        {
            var students = _context.Students.ToList();
            return View(students);
        }

        public IActionResult Create() => View();

        [HttpPost]
        public IActionResult Create(Student student)
        {
            if (ModelState.IsValid)
            {
                _context.Students.Add(student);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(student);
        }
    }
}
