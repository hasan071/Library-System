using Library.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.DatabaseContext
{
    public class DBContext : DbContext
    {
        public DbSet<Book> Books => Set<Book>();
        public DbSet<Loan> Loans => Set<Loan>();

        protected override void OnConfiguring(
            DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=(localdb)\MSSQLLocalDB;Database=LibraryDB;Trusted_Connection=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Book>()
                .Property(book => book.Title)
                .IsRequired()
                .HasMaxLength(150);

            modelBuilder.Entity<Book>()
                .Property(book => book.Author)
                .IsRequired()
                .HasMaxLength(100);

            modelBuilder.Entity<Loan>()
                .Property(loan => loan.BorrowerName)
                .IsRequired()
                .HasMaxLength(100);

            modelBuilder.Entity<Loan>()
                .HasOne(loan => loan.Book)
                .WithMany(book => book.Loans)
                .HasForeignKey(loan => loan.BookId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Book>().HasData(
            new Book
            {
                Id = 1,
                Title = "Introduction to Algorithms",
                Author = "Thomas H. Cormen",
                Category = "Computer Science",
                TotalCopies = 5,
                AvailableCopies = 4
            },
            new Book
            {
                Id = 2,
                Title = "Clean Code",
                Author = "Robert C. Martin",
                Category = "Computer Science",
                TotalCopies = 3,
                AvailableCopies = 3
            },
            new Book
            {
                Id = 3,
                Title = "The Hobbit",
                Author = "J. R. R. Tolkien",
                Category = "Fantasy",
                TotalCopies = 4,
                AvailableCopies = 2
            },
            new Book
            {
                Id = 4,
                Title = "A Brief History of Time",
                Author = "Stephen Hawking",
                Category = "Science",
                TotalCopies = 2,
                AvailableCopies = 2
            },
            new Book
            {
                Id = 5,
                Title = "The Alchemist",
                Author = "Paulo Coelho",
                Category = "Fiction",
                TotalCopies = 6,
                AvailableCopies = 5
            },
            new Book
            {
                Id = 6,
                Title = "The Alchemist",
                Author = "Paulo Coelho",
                Category = "Fiction",
                TotalCopies = 6,
                AvailableCopies = 5
            },
            new Book
            {
                Id = 7,
                Title = "The Alchemist",
                Author = "Paulo Coelho",
                Category = "Fiction",
                TotalCopies = 6,
                AvailableCopies = 5
            },
            new Book
            {
                Id = 8,
                Title = "The Alchemist",
                Author = "Paulo Coelho",
                Category = "Fiction",
                TotalCopies = 7,
                AvailableCopies = 4
            },
            new Book
            {
                Id = 9,
                Title = "The Alchemist",
                Author = "Paulo Coelho",
                Category = "Fiction",
                TotalCopies = 10,
                AvailableCopies = 3
            }
        );
        }
    }
}
