using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EF_Core_01.Migrations
{
    /// <inheritdoc />
    public partial class MakeRelationManyToManyBetweenCourseAndStudent : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CourseId",
                table: "Stud_Courses",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "StudentId",
                table: "Stud_Courses",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Stud_Courses_CourseId",
                table: "Stud_Courses",
                column: "CourseId");

            migrationBuilder.CreateIndex(
                name: "IX_Stud_Courses_StudentId",
                table: "Stud_Courses",
                column: "StudentId");

            migrationBuilder.AddForeignKey(
                name: "FK_Stud_Courses_Courses_CourseId",
                table: "Stud_Courses",
                column: "CourseId",
                principalTable: "Courses",
                principalColumn: "Id",
                onDelete: ReferentialAction.NoAction);

            migrationBuilder.AddForeignKey(
                name: "FK_Stud_Courses_Students_StudentId",
                table: "Stud_Courses",
                column: "StudentId",
                principalTable: "Students",
                principalColumn: "Id",
                onDelete: ReferentialAction.NoAction);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Stud_Courses_Courses_CourseId",
                table: "Stud_Courses");

            migrationBuilder.DropForeignKey(
                name: "FK_Stud_Courses_Students_StudentId",
                table: "Stud_Courses");

            migrationBuilder.DropIndex(
                name: "IX_Stud_Courses_CourseId",
                table: "Stud_Courses");

            migrationBuilder.DropIndex(
                name: "IX_Stud_Courses_StudentId",
                table: "Stud_Courses");

            migrationBuilder.DropColumn(
                name: "CourseId",
                table: "Stud_Courses");

            migrationBuilder.DropColumn(
                name: "StudentId",
                table: "Stud_Courses");
        }
    }
}
