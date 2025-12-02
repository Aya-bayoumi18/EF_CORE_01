using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EF_Core_01.Migrations
{
    /// <inheritdoc />
    public partial class MakeRelationOneToManyBetweenStudentAndDepartment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "StudentDepartmentId",
                table: "Students",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Students_StudentDepartmentId",
                table: "Students",
                column: "StudentDepartmentId");

            migrationBuilder.AddForeignKey(
                name: "FK_Students_Departments_StudentDepartmentId",
                table: "Students",
                column: "StudentDepartmentId",
                principalTable: "Departments",
                principalColumn: "Id",
                onDelete: ReferentialAction.NoAction);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Students_Departments_StudentDepartmentId",
                table: "Students");

            migrationBuilder.DropIndex(
                name: "IX_Students_StudentDepartmentId",
                table: "Students");

            migrationBuilder.DropColumn(
                name: "StudentDepartmentId",
                table: "Students");
        }
    }
}
