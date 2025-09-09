namespace LibraryMVC.Models
{
    public class Book
    {
        public int BookId { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public bool IsIssued { get; set; }

        public ICollection<BookIssue> BookIssues { get; set; } = new List<BookIssue>();
    }
}
