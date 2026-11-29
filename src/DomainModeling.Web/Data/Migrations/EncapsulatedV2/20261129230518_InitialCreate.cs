using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace DomainModeling.Web.Data.Migrations.EncapsulatedV2;

/// <inheritdoc />
public partial class _20261129230518_InitialCreate : Migration
{
  /// <inheritdoc />
  protected override void Up(MigrationBuilder migrationBuilder)
  {
    migrationBuilder.EnsureSchema(
        name: "encapsulatedv2");

    migrationBuilder.CreateTable(
        name: "Projects",
        schema: "encapsulatedv2",
        columns: table => new
        {
          Id = table.Column<int>(type: "integer", nullable: false)
                .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
          Name = table.Column<string>(type: "text", nullable: false)
        },
        constraints: table =>
        {
          table.PrimaryKey("PK_Projects", x => x.Id);
        });

    migrationBuilder.CreateTable(
        name: "ToDoItem",
        schema: "encapsulatedv2",
        columns: table => new
        {
          Id = table.Column<int>(type: "integer", nullable: false)
                .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
          Name = table.Column<string>(type: "text", nullable: false),
          Description = table.Column<string>(type: "text", nullable: false),
          IsDone = table.Column<bool>(type: "boolean", nullable: false),
          ProjectId = table.Column<int>(type: "integer", nullable: true)
        },
        constraints: table =>
        {
          table.PrimaryKey("PK_ToDoItem", x => x.Id);
          table.ForeignKey(
                  name: "FK_ToDoItem_Projects_ProjectId",
                  column: x => x.ProjectId,
                  principalSchema: "encapsulatedv2",
                  principalTable: "Projects",
                  principalColumn: "Id");
        });

    migrationBuilder.CreateIndex(
        name: "IX_ToDoItem_ProjectId",
        schema: "encapsulatedv2",
        table: "ToDoItem",
        column: "ProjectId");
  }

  /// <inheritdoc />
  protected override void Down(MigrationBuilder migrationBuilder)
  {
    migrationBuilder.DropTable(
        name: "ToDoItem",
        schema: "encapsulatedv2");

    migrationBuilder.DropTable(
        name: "Projects",
        schema: "encapsulatedv2");
  }
}
