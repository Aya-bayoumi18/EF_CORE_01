using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EF_Core_01.Migrations
{
    /// <inheritdoc />
    public partial class MakeRelationOneToManyBetweenInstractorAndDepartment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "InsDepartmentId",
                table: "Instractors",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Instractors_InsDepartmentId",
                table: "Instractors",
                column: "InsDepartmentId");

            migrationBuilder.AddForeignKey(
                name: "FK_Instractors_Departments_InsDepartmentId",
                table: "Instractors",
                column: "InsDepartmentId",
                principalTable: "Departments",
                principalColumn: "Id",
                onDelete: ReferentialAction.NoAction);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Instractors_Departments_InsDepartmentId",
                table: "Instractors");

            migrationBuilder.DropIndex(
                name: "IX_Instractors_InsDepartmentId",
                table: "Instractors");

            migrationBuilder.DropColumn(
                name: "InsDepartmentId",
                table: "Instractors");
        }
    }
}
