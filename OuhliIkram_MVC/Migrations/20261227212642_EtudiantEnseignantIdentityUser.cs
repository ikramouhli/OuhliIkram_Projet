using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OuhliIkram_MVC.Migrations;

/// <inheritdoc />
public partial class _20261227212642_EtudiantEnseignantIdentityUser : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "IdentityUserId",
            table: "Etudiants",
            type: "nvarchar(450)",
            maxLength: 450,
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "IdentityUserId",
            table: "Enseignants",
            type: "nvarchar(450)",
            maxLength: 450,
            nullable: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "IdentityUserId",
            table: "Etudiants");

        migrationBuilder.DropColumn(
            name: "IdentityUserId",
            table: "Enseignants");
    }
}
