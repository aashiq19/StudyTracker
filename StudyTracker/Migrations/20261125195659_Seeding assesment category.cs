using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace StudyTracker.Migrations
{
    /// <inheritdoc />
    public partial class Seedingassesmentcategory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "TaskType",
                table: "Todo",
                newName: "AssesmentCategoryId");

            migrationBuilder.InsertData(
                table: "AssesmentCategories",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Assignment" },
                    { 2, "Quiz" },
                    { 3, "Mid" },
                    { 4, "Final" },
                    { 5, "Lab Assignment" },
                    { 6, "Lab Quiz" },
                    { 7, "Lab Mid" },
                    { 8, "Lab Final" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Todo_AssesmentCategoryId",
                table: "Todo",
                column: "AssesmentCategoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_Todo_AssesmentCategories_AssesmentCategoryId",
                table: "Todo",
                column: "AssesmentCategoryId",
                principalTable: "AssesmentCategories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Todo_AssesmentCategories_AssesmentCategoryId",
                table: "Todo");

            migrationBuilder.DropIndex(
                name: "IX_Todo_AssesmentCategoryId",
                table: "Todo");

            migrationBuilder.DeleteData(
                table: "AssesmentCategories",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "AssesmentCategories",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "AssesmentCategories",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "AssesmentCategories",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "AssesmentCategories",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "AssesmentCategories",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "AssesmentCategories",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "AssesmentCategories",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.RenameColumn(
                name: "AssesmentCategoryId",
                table: "Todo",
                newName: "TaskType");
        }
    }
}
