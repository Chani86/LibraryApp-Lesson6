using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LibraryDAL.Migrations
{
    public partial class RenameBorrowerToUser : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameTable(
                name: "Borrowers",
                newName: "Users");

            migrationBuilder.RenameColumn(
                name: "BorrowerId",
                table: "Users",
                newName: "UserId");

            migrationBuilder.RenameColumn(
                name: "BorrowerId",
                table: "Loans",
                newName: "UserId");

            migrationBuilder.RenameIndex(
                name: "IX_Loans_BorrowerId",
                table: "Loans",
                newName: "IX_Loans_UserId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameIndex(
                name: "IX_Loans_UserId",
                table: "Loans",
                newName: "IX_Loans_BorrowerId");

            migrationBuilder.RenameColumn(
                name: "UserId",
                table: "Loans",
                newName: "BorrowerId");

            migrationBuilder.RenameColumn(
                name: "UserId",
                table: "Users",
                newName: "BorrowerId");

            migrationBuilder.RenameTable(
                name: "Users",
                newName: "Borrowers");
        }
    }
}