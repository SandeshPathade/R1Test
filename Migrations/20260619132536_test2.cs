using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace R1Test.Migrations
{
    /// <inheritdoc />
    public partial class test2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "5af9cf9e-4347-43a8-901e-f0354f5d00ce", "AQAAAAIAAYagAAAAEAnl4/NsbmGqM7mEzd5vweZOxSSJfwk09I7Qx8R//GyAsl+u3s3B+ydd8v57tF8fVA==", "7cc52ec8-e618-41b8-afee-388b1326b05e" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "2",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "89ef5624-9e0f-42f6-8169-43af82b078ba", "AQAAAAIAAYagAAAAEKPB782vnIDtO4LRgIJwRCUF9AODhknXCJm8l+vyjlc0XbsvmXkfpwouyUrYGkOX+Q==", "3ede5b60-ca25-4cba-8935-c08e66f43f32" });
        }
    }
}
