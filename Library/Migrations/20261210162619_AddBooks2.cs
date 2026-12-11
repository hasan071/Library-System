using Microsoft.EntityFrameworkCore.Migrations;

namespace Library.Migrations
{
    public partial class AddBooks2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Books",
                columns: new[] { "Id", "Author", "AvailableCopies", "Category", "Title", "TotalCopies" },
                values: new object[,]
                {
                    { 6, "Paulo Coelho", 5, "Fiction", "The Alchemist", 6 },
                    { 7, "Paulo Coelho", 5, "Fiction", "The Alchemist", 6 },
                    { 8, "Paulo Coelho", 4, "Fiction", "The Alchemist", 7 },
                    { 9, "Paulo Coelho", 3, "Fiction", "The Alchemist", 10 }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 9);
        }
    }
}
