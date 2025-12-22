using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EduTrack.Web.Mvc.Migrations
{
    /// <inheritdoc />
    public partial class MoreData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Grades",
                keyColumn: "GradeId",
                keyValue: 1,
                columns: new[] { "DateCreated", "TypeOfControl" },
                values: new object[] { new DateTime(2025, 12, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Lab" });

            migrationBuilder.UpdateData(
                table: "Grades",
                keyColumn: "GradeId",
                keyValue: 2,
                columns: new[] { "DateCreated", "TypeOfControl" },
                values: new object[] { new DateTime(2025, 12, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "Exam" });

            migrationBuilder.InsertData(
                table: "Grades",
                columns: new[] { "GradeId", "DateCreated", "IsPassed", "Score", "Status", "StudentId", "SubjectId", "TypeOfControl" },
                values: new object[] { 3, new DateTime(2025, 12, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), false, 55, 1, 2, 1, "Lab" });

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "StudentId",
                keyValue: 1,
                columns: new[] { "FullName", "Group" },
                values: new object[] { "Yelyzaveta Kozii", "IPZ-34" });

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "StudentId",
                keyValue: 2,
                columns: new[] { "FullName", "Group" },
                values: new object[] { "Ivan Petrenko", "IPZ-31" });

            migrationBuilder.InsertData(
                table: "Students",
                columns: new[] { "StudentId", "FullName", "Group", "Speciality" },
                values: new object[,]
                {
                    { 3, "Anna Sydorenko", "IPZ-34", "Software Engineering" },
                    { 4, "Yevhen Kovalenko", "IPZ-32", "Cyber Security" }
                });

            migrationBuilder.UpdateData(
                table: "Subjects",
                keyColumn: "SubjectId",
                keyValue: 2,
                column: "Name",
                value: "Database Systems");

            migrationBuilder.InsertData(
                table: "Subjects",
                columns: new[] { "SubjectId", "Credits", "Name" },
                values: new object[] { 3, 3, "Web Development" });

            migrationBuilder.InsertData(
                table: "Grades",
                columns: new[] { "GradeId", "DateCreated", "IsPassed", "Score", "Status", "StudentId", "SubjectId", "TypeOfControl" },
                values: new object[] { 4, new DateTime(2025, 12, 22, 16, 57, 51, 415, DateTimeKind.Local).AddTicks(3987), true, 88, 2, 3, 3, "Test" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "GradeId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "GradeId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "StudentId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "StudentId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Subjects",
                keyColumn: "SubjectId",
                keyValue: 3);

            migrationBuilder.UpdateData(
                table: "Grades",
                keyColumn: "GradeId",
                keyValue: 1,
                columns: new[] { "DateCreated", "TypeOfControl" },
                values: new object[] { new DateTime(2025, 12, 22, 16, 27, 52, 851, DateTimeKind.Local).AddTicks(6143), "Лабораторна" });

            migrationBuilder.UpdateData(
                table: "Grades",
                keyColumn: "GradeId",
                keyValue: 2,
                columns: new[] { "DateCreated", "TypeOfControl" },
                values: new object[] { new DateTime(2025, 12, 21, 16, 27, 52, 851, DateTimeKind.Local).AddTicks(6562), "Курсова" });

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "StudentId",
                keyValue: 1,
                columns: new[] { "FullName", "Group" },
                values: new object[] { "Єлизавета Козій", "ІПЗ-34" });

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "StudentId",
                keyValue: 2,
                columns: new[] { "FullName", "Group" },
                values: new object[] { "Іван Петренко", "ІПЗ-31" });

            migrationBuilder.UpdateData(
                table: "Subjects",
                keyColumn: "SubjectId",
                keyValue: 2,
                column: "Name",
                value: "Бази даних");
        }
    }
}
