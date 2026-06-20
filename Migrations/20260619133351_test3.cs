using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace R1Test.Migrations
{
    /// <inheritdoc />
    public partial class test3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "UpdatedBy",
                table: "students",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "CreatedBy",
                table: "students",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "6a69137c-97c7-4590-ab11-ee72006a7bc9", "AQAAAAIAAYagAAAAEKpRHOLQJ5Q4uU7PXUDpgu39YEA4QYJr4/O7T8RZg6MtY/brA7xq6aFch093ikyzXA==", "c1320604-ae94-4bdd-8c16-7bf3286316f4" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "2",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "ebb39034-644a-4391-8942-e76f9536b798", "AQAAAAIAAYagAAAAEPq6/EH1qvNlbXwnhXyziE36DKSEFw49gytnXVfvqeeaTxRkkwA7SF/aNuLJbCUeyQ==", "e57e0b76-4049-4a78-9350-ed884e5d38d4" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "UpdatedBy",
                table: "students",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedBy",
                table: "students",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "c61a4ea0-e9b4-4bd9-862b-20667f516940", "AQAAAAIAAYagAAAAEIJI665yJs+2TXCtD7IuwqqOIayhpXHM1/Xph6iybMdHexdoztk7Z3KnBDWAlz0KCg==", "d16db5ed-644c-4f73-a394-3c501585cf16" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "2",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "792bb876-2d91-4fae-a5d2-368041427ef3", "AQAAAAIAAYagAAAAEL10g3iFSlnzv+6oeyBqMTj5CPO4ZtxLM+onl3HmWvAdeuD3c4RWwkaIa6mXqKjJ6g==", "3c3a3fd1-23f8-4634-8c21-8cc4afd634eb" });
        }
    }
}
