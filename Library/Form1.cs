using Library.DatabaseContext;
using Library.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Library
{
    public partial class Form1 : Form
    {
        private readonly DBContext _context;
        int totalBooks = 0;
        int totalCopies = 0;
        int totalBorrowed = 0;
        public Form1()
        {
            InitializeComponent();
            _context = new DBContext();
        }

        private void LoadBooks()
        {
            // Fetch all books from the database
            var books = _context.Books.Select(b => new
            {
                b.Id,
                b.Title,
                b.Author,
                b.Category,
                b.AvailableCopies
            }).ToList();
            // Bind the fetched books to the DataGridView
            dataGridView1.DataSource = books;
            // Calculate total copies
            totalCopies = books.Sum(b => b.AvailableCopies);
            // Calculate total books
            totalBooks = books.Count;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Load categories from the database
            List<string> categories = _context.Books.Select(b => b.Category).Distinct().ToList();
            // Bind categories to the ComboBoxes
            comboBoxCategory.DataSource = categories;
            comboBoxCategoryBorrower.DataSource = categories;
            // Load books and update labels on table
            LoadBooks();
            // Update labels with total books count
            lblTotalBooksCount.Text = totalBooks.ToString();
            // Update available copies count
            lblAvailableCopiesCount.Text = totalCopies.ToString();
            // Disable the delete button
            btnDelete.Enabled = false;
        }

        // Event handler for the "Add Book" button click
        private void btnAddBook_Click(object sender, EventArgs e)
        {
            // Create a new Book object and set its properties based on user input
            Book newBook = new Book
            {
                Title = textBoxBookTitle.Text,
                Author = textBoxAuthor.Text,
                Category = comboBoxCategory.Text,
                TotalCopies = (int)numericUpDownCopies.Value,
                AvailableCopies = (int)numericUpDownCopies.Value
            };
            // Validate that all required fields are filled in
            if (textBoxBookTitle.Text == "" || textBoxAuthor.Text == "" || numericUpDownCopies.Value == 0)
            {
                MessageBox.Show("Please fill in all fields.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            // Add the new book to the database
            _context.Books.Add(newBook);
            // Save changes to the database
            _context.SaveChanges();
            // Refresh the DataGridView to show the newly added book
            LoadBooks();
            // Update the total books count label
            lblTotalBooksCount.Text = totalBooks.ToString();
            // Update the available copies count label
            lblAvailableCopiesCount.Text = totalCopies.ToString();
            // Show a success message to the user
            MessageBox.Show("Book added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            // Clear the input fields for the next entry
            textBoxBookTitle.Text = "";
            textBoxAuthor.Text = "";
            comboBoxCategory.Text = "";
            numericUpDownCopies.Value = 0;
        }

        private void lblAvailableCopiesCount_Click(object sender, EventArgs e)
        {

        }

        // Event handler for the "Clear Fields" button click
        private void btnClearFields_Click(object sender, EventArgs e)
        {
            // Validate that all required fields are filled in before clearing
            if (textBoxBookTitle.Text == "" || textBoxAuthor.Text == "" || numericUpDownCopies.Value == 0)
            {
                MessageBox.Show("All fields already cleared.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            MessageBox.Show("Fields cleared successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            textBoxBookTitle.Text = "";
            textBoxAuthor.Text = "";
            comboBoxCategory.Text = "";
            numericUpDownCopies.Value = 0;
        }

        // Event handler for the "Search" button click
        private void btnSearch_Click(object sender, EventArgs e)
        {
            // Clear the DataGridView before performing the search
            dataGridView1.DataSource = null;
            // Check if the search textbox is empty
            if (textBoxSearch.Text == "")
            {
                MessageBox.Show("Please fill in the search field and try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                LoadBooks();
                return;
            }
            // Perform the search in the database based on the search textbox input
            dataGridView1.DataSource = _context.Books
                .Where(b => b.Title.Contains(textBoxSearch.Text.Trim()) || b.Author.Contains(textBoxSearch.Text.Trim()) || b.Category.Contains(textBoxSearch.Text.Trim()))
                .Select(b => new
                {
                    b.Id,
                    b.Title,
                    b.Author,
                    b.Category,
                    b.AvailableCopies
                }).ToList();
            btnDel.Enabled = true;
        }

        // Event handler for the "Reset" button click
        private void btnReset_Click(object sender, EventArgs e)
        {
            // Clear the DataGridView and reset the search textbox
            LoadBooks();
            textBoxSearch.Text = "";
            btnDel.Enabled = false;
        }

        // Event handler for the "Delete" button click
        private void btnDel_Click(object sender, EventArgs e)
        {
            // Get the currently selected (row) in the DataGridView
            var selectedRow = dataGridView1.CurrentRow;
            // Check if a row is selected
            if (selectedRow != null)
            {
                // Get the book ID from the selected row
                int bookId = (int)selectedRow.Cells["Id"].Value;
                // Find the book in the database using the book ID
                var book = _context.Books.Find(bookId);
                // Check if the book exists in the database
                if (book != null)
                {
                    // Ask user to confirm the deletion
                    var confirm = MessageBox.Show($"Are you sure you want to delete \"{book.Title}\" by {book.Author}?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    // If user selects "No", exit the method
                    if (confirm == DialogResult.No)
                        return;

                    // Remove the book from the database
                    _context.Books.Remove(book);
                    // Save changes to the database
                    _context.SaveChanges();
                    LoadBooks();
                    // Show a success message to the user
                    MessageBox.Show("Book deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    lblTotalBooksCount.Text = totalBooks.ToString();
                    lblAvailableCopiesCount.Text = totalCopies.ToString();
                }
            }
            btnDel.Enabled = false;
            textBoxSearch.Text = "";
            textBoxSearch.Focus();
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        // Event handler for the "Borrow" button click
        private void btnBorrow_Click(object sender, EventArgs e)
        {
            // Get the borrower's name, book title, author, and category from the TextBoxes and ComboBox
            string borrowerName = textBoxNameBorrower.Text;
            string bookTitle = textBoxBookTitleBorrower.Text;
            string bookAuthor = textBoxAuthorBorrow.Text;
            string bookCategory = comboBoxCategoryBorrower.Text;

            // Check Book Title, Author and Borrower Name TextBoxes
            if (string.IsNullOrWhiteSpace(bookTitle) ||
                string.IsNullOrWhiteSpace(bookAuthor) ||
                string.IsNullOrWhiteSpace(borrowerName))
            {
                MessageBox.Show("Enter the borrower's name, book title, and author.");
                textBoxBookTitleBorrower.Focus();
                return;
            }

            // Find the book in the database based on title, author, and category
            var book = _context.Books.FirstOrDefault(b => b.Title == bookTitle && b.Author == bookAuthor && b.Category == bookCategory);

            // Check if the book exists
            if (book == null)
            {
                MessageBox.Show("Book not found. Check the title and author.");
                return;
            }

            // Check if the book has available copies or not
            if (book.AvailableCopies <= 0)
            {
                MessageBox.Show("There are no available copies of this book.");
                return;
            }

            // Create a new Loan object (Borrowed Book) and set its properties
            var newLoan = new Loan
            {
                BorrowerName = borrowerName,
                BorrowDate = DateTime.Now,
                BookId = book.Id,
                IsReturned = false
            };

            // Decrease the available copies of the book by 1
            book.AvailableCopies -= 1;
            // Add the new loan to the database and save changes and refresh the DataGridView
            _context.Loans.Add(newLoan);
            _context.SaveChanges();
            LoadBooks();

            // Update the available copies count label
            lblAvailableCopiesCount.Text = _context.Books.Sum(b => b.AvailableCopies).ToString();

            // Count Borrowed Books When IsReturned is False
            // Display the count of borrowed books in the lblBorrowedCount label
            lblBorrowedCount.Text = _context.Loans.Count(l => !l.IsReturned).ToString();

            // Show a success message to the user
            MessageBox.Show($"{borrowerName} Borrowed {bookTitle} Book successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Event handler for the "Return" button click
        // Like Borrow, but it sets IsReturned to true and increases AvailableCopies by 1
        private void btnReturn_Click(object sender, EventArgs e)
        {
            // Get the borrower's name, book title, author, and category from the TextBoxes and ComboBox
            string borrowerName = textBoxNameBorrower.Text;
            string bookTitle = textBoxBookTitleBorrower.Text;
            string bookAuthor = textBoxAuthorBorrow.Text;
            string bookCategory = comboBoxCategoryBorrower.Text;


            // Check Book Title, Author and Borrower Name TextBoxes
            if (string.IsNullOrWhiteSpace(bookTitle) ||
                string.IsNullOrWhiteSpace(bookAuthor) ||
                string.IsNullOrWhiteSpace(borrowerName))
            {
                MessageBox.Show("Enter the borrower's name, book title, and author.");
                textBoxBookTitleBorrower.Focus();
                return;
            }

            // Find the book in the database based on title, author, and category
            var Borrowerbook = _context.Loans.FirstOrDefault(b => b.BorrowerName == borrowerName &&
            b.IsReturned == false && b.Book.Title == bookTitle && b.Book.Author == bookAuthor && b.Book.Category == bookCategory);

            // Check if the book exists and has available copies
            if (Borrowerbook == null)
            {
                MessageBox.Show("Book not found. Check the title and author.");
                return;
            }
            // Find the book in the database based on the BookId from the loan record
            var book = _context.Books.FirstOrDefault(b => b.Id == Borrowerbook.BookId);
            // Check if the book exists
            if (book == null)
            {
                MessageBox.Show("The book linked to this loan was not found.");
                return;
            }
            // Mark the loan as returned
            Borrowerbook.IsReturned = true;
            // Set the return date to the current date and time
            Borrowerbook.ReturnDate = DateTime.Now;
            // Increase the available copies of the book by 1
            book.AvailableCopies += 1;
            // Save changes to the database and refresh the DataGridView
            _context.SaveChanges();
            LoadBooks();

            // Update the available copies count label
            lblAvailableCopiesCount.Text = _context.Books.Sum(b => b.AvailableCopies).ToString();

            // Count Borrowed Books When IsReturned is False
            // Then Display the count of borrowed books in the lblBorrowedCount label
            lblBorrowedCount.Text = _context.Loans.Count(l => !l.IsReturned).ToString();

            MessageBox.Show("Book returned successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Event handler for the "Delete" button click in the Borrower section
        private void btnDelete_Click(object sender, EventArgs e)
        {
            // Get the book title, author, and category from the TextBoxes and ComboBox
            string bookTitle = textBoxBookTitleBorrower.Text;
            string bookAuthor = textBoxAuthorBorrow.Text;
            string bookCategory = comboBoxCategoryBorrower.Text;


            // Check Book Title and Author TextBoxes
            if (string.IsNullOrWhiteSpace(bookTitle) ||
                string.IsNullOrWhiteSpace(bookAuthor))
            {
                MessageBox.Show("Enter the borrower's name, book title, and author.");
                textBoxBookTitleBorrower.Focus();
                return;
            }

            // Find the book in the database based on title, author, and category
            var book = _context.Books.FirstOrDefault(b => b.Title == bookTitle && b.Author == bookAuthor && b.Category == bookCategory);

            // Check if the book exists and has available copies
            if (book == null)
            {
                MessageBox.Show("Book not found. Check the title and author.");
                return;
            }

            // Check if the book has any loan records
            bool hasLoans = _context.Loans.Any(l => l.BookId == book.Id);
            // If Book Borrowed, Show MessageBox and Return
            if (hasLoans)
            {
                MessageBox.Show(
                    "This book has loan records and cannot be deleted.",
                    "Cannot Delete",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }
            // Ask user to confirm the deletion of the book
            var confirm = MessageBox.Show($"Delete \"{book.Title}\" by {book.Author}?","Confirm Delete",MessageBoxButtons.YesNo,MessageBoxIcon.Question);
            // If user selects "No", exit the method
            if (confirm == DialogResult.No)
                return;

            // Remove the book from the database and save changes
            _context.Books.Remove(book);
            _context.SaveChanges();
            LoadBooks();
            lblTotalBooksCount.Text = totalBooks.ToString();
            lblAvailableCopiesCount.Text = totalCopies.ToString();
            MessageBox.Show("Book deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Event handler for the "Delete" checkbox state change
        private void checkBoxDelete_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxDelete.Checked == true)
            {
                // Enable the delete button and disable the borrower's name TextBox when the checkbox is checked
                btnDelete.Enabled = true;
                textBoxNameBorrower.Enabled = false;
            }
            else
            {
                // Disable the delete button and enable the borrower's name TextBox when the checkbox is unchecked
                btnDelete.Enabled = false;
                textBoxNameBorrower.Enabled = true;
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            //textBoxSearch.Clear();
            //textBoxSearch.Focus();
        }
    }
}
