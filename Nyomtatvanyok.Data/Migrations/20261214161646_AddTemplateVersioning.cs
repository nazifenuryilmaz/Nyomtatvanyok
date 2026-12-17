using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Nyomtatvanyok.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddTemplateVersioning : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsArchived",
                table: "FormTemplates",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "PreviousVersionId",
                table: "FormTemplates",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Version",
                table: "FormTemplates",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.CreateIndex(
                name: "IX_FormTemplates_PreviousVersionId",
                table: "FormTemplates",
                column: "PreviousVersionId");

            migrationBuilder.AddForeignKey(
                name: "FK_FormTemplates_FormTemplates_PreviousVersionId",
                table: "FormTemplates",
                column: "PreviousVersionId",
                principalTable: "FormTemplates",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FormTemplates_FormTemplates_PreviousVersionId",
                table: "FormTemplates");

            migrationBuilder.DropIndex(
                name: "IX_FormTemplates_PreviousVersionId",
                table: "FormTemplates");

            migrationBuilder.DropColumn(
                name: "IsArchived",
                table: "FormTemplates");

            migrationBuilder.DropColumn(
                name: "PreviousVersionId",
                table: "FormTemplates");

            migrationBuilder.DropColumn(
                name: "Version",
                table: "FormTemplates");
        }
    }
}
