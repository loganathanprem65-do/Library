
using System.Collections.Generic;

namespace LibraryMVC.Models
{
    public class BookIndexViewModel
    {
        public IEnumerable<Book> Books { get; set; }
        public IEnumerable<Student> Students { get; set; }
    }
}
