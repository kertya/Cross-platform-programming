using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EduTrack.Web.Mvc.Migrations
{
    /// <inheritdoc />
    public partial class SyncLab4Models : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Grades",
                keyColumn: "GradeId",
                keyValue: 1,
                column: "DateCreated",
                value: new DateTime(2025, 12, 22, 16, 27, 52, 851, DateTimeKind.Local).AddTicks(6143));

            migrationBuilder.UpdateData(
                table: "Grades",
                keyColumn: "GradeId",
                keyValue: 2,
                column: "DateCreated",
                value: new DateTime(2025, 12, 21, 16, 27, 52, 851, DateTimeKind.Local).AddTicks(6562));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Grades",
                keyColumn: "GradeId",
                keyValue: 1,
                column: "DateCreated",
                value: new DateTime(2025, 12, 22, 16, 26, 24, 573, DateTimeKind.Local).AddTicks(7703));

            migrationBuilder.UpdateData(
                table: "Grades",
                keyColumn: "GradeId",
                keyValue: 2,
                column: "DateCreated",
                value: new DateTime(2025, 12, 21, 16, 26, 24, 573, DateTimeKind.Local).AddTicks(8116));
        }
    }
}
