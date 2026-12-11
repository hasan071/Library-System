using Microsoft.EntityFrameworkCore.Migrations;

namespace Library.Migrations
{
    public partial class AddBooks : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Books",
                columns: new[] { "Id", "Author", "AvailableCopies", "Category", "Title", "TotalCopies" },
                values: new object[,]
                {
                    { 1, "Thomas H. Cormen", 4, "Computer Science", "Introduction to Algorithms", 5 },
                    { 2, "Robert C. Martin", 3, "Computer Science", "Clean Code", 3 },
                    { 3, "J. R. R. Tolkien", 2, "Fantasy", "The Hobbit", 4 },
                    { 4, "Stephen Hawking", 2, "Science", "A Brief History of Time", 2 },
                    { 5, "Paulo Coelho", 5, "Fiction", "The Alchemist", 6 }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 5);
        }
    }
}
