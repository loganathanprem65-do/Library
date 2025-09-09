using Microsoft.EntityFrameworkCore;
using LibraryMVC.Models;

namespace LibraryMVC.Data
{
    public class LibraryContext : DbContext
    {
        public LibraryContext(DbContextOptions<LibraryContext> options) : base(options) { }

        public DbSet<Book> Books { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<BookIssue> BookIssues { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Map entities to lowercase PostgreSQL tables
            modelBuilder.Entity<Book>().ToTable("books");
            modelBuilder.Entity<Student>().ToTable("students");
            modelBuilder.Entity<BookIssue>().ToTable("bookissues");

            // Define primary keys
            modelBuilder.Entity<Book>().HasKey(b => b.BookId);
            modelBuilder.Entity<Student>().HasKey(s => s.StudentId);
            modelBuilder.Entity<BookIssue>().HasKey(bi => bi.IssueId);

            // Relationships
            modelBuilder.Entity<BookIssue>()
                .HasOne(bi => bi.Book)
                .WithMany(b => b.BookIssues)
                .HasForeignKey(bi => bi.BookId);

            modelBuilder.Entity<BookIssue>()
                .HasOne(bi => bi.Student)
                .WithMany(s => s.BookIssues)
                .HasForeignKey(bi => bi.StudentId);
        }


    }
}
