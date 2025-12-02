using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EF_Core_01.Migrations
{
    /// <inheritdoc />
    public partial class MakeRelationOneToManyBetweenCourseAndTopic : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CourseTopicId",
                table: "Topics",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Topics_CourseTopicId",
                table: "Topics",
                column: "CourseTopicId");

            migrationBuilder.AddForeignKey(
                name: "FK_Topics_Courses_CourseTopicId",
                table: "Topics",
                column: "CourseTopicId",
                principalTable: "Courses",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Topics_Courses_CourseTopicId",
                table: "Topics");

            migrationBuilder.DropIndex(
                name: "IX_Topics_CourseTopicId",
                table: "Topics");

            migrationBuilder.DropColumn(
                name: "CourseTopicId",
                table: "Topics");
        }
    }
}
