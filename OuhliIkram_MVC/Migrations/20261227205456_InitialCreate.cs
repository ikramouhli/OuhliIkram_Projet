using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OuhliIkram_MVC.Migrations;

/// <inheritdoc />
public partial class _20261227205456_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Enseignants",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Nom = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Prenom = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Email = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                Specialite = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Enseignants", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Filieres",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Nom = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Code = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Filieres", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Matieres",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Nom = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Code = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                Coefficient = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Matieres", x => x.Id);
                table.CheckConstraint("CK_Matiere_Coefficient", "[Coefficient] > 0");
            });

        migrationBuilder.CreateTable(
            name: "Classes",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Nom = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Niveau = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                FiliereId = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Classes", x => x.Id);
                table.ForeignKey(
                    name: "FK_Classes_Filieres_FiliereId",
                    column: x => x.FiliereId,
                    principalTable: "Filieres",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Affectations",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ClasseId = table.Column<int>(type: "int", nullable: false),
                MatiereId = table.Column<int>(type: "int", nullable: false),
                EnseignantId = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Affectations", x => x.Id);
                table.ForeignKey(
                    name: "FK_Affectations_Classes_ClasseId",
                    column: x => x.ClasseId,
                    principalTable: "Classes",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Affectations_Enseignants_EnseignantId",
                    column: x => x.EnseignantId,
                    principalTable: "Enseignants",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Affectations_Matieres_MatiereId",
                    column: x => x.MatiereId,
                    principalTable: "Matieres",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Etudiants",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Matricule = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                Nom = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Prenom = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Email = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                DateNaissance = table.Column<DateTime>(type: "datetime2", nullable: false),
                ClasseId = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Etudiants", x => x.Id);
                table.ForeignKey(
                    name: "FK_Etudiants_Classes_ClasseId",
                    column: x => x.ClasseId,
                    principalTable: "Classes",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Absences",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                Justifiee = table.Column<bool>(type: "bit", nullable: false),
                Motif = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                EtudiantId = table.Column<int>(type: "int", nullable: false),
                MatiereId = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Absences", x => x.Id);
                table.ForeignKey(
                    name: "FK_Absences_Etudiants_EtudiantId",
                    column: x => x.EtudiantId,
                    principalTable: "Etudiants",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Absences_Matieres_MatiereId",
                    column: x => x.MatiereId,
                    principalTable: "Matieres",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Notes",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Valeur = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                DateEvaluation = table.Column<DateTime>(type: "datetime2", nullable: false),
                TypeEvaluation = table.Column<int>(type: "int", nullable: false),
                EtudiantId = table.Column<int>(type: "int", nullable: false),
                MatiereId = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Notes", x => x.Id);
                table.CheckConstraint("CK_Note_Valeur", "[Valeur] >= 0 AND [Valeur] <= 20");
                table.ForeignKey(
                    name: "FK_Notes_Etudiants_EtudiantId",
                    column: x => x.EtudiantId,
                    principalTable: "Etudiants",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Notes_Matieres_MatiereId",
                    column: x => x.MatiereId,
                    principalTable: "Matieres",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Absences_EtudiantId",
            table: "Absences",
            column: "EtudiantId");

        migrationBuilder.CreateIndex(
            name: "IX_Absences_MatiereId",
            table: "Absences",
            column: "MatiereId");

        migrationBuilder.CreateIndex(
            name: "IX_Affectations_ClasseId_MatiereId",
            table: "Affectations",
            columns: new[] { "ClasseId", "MatiereId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Affectations_EnseignantId",
            table: "Affectations",
            column: "EnseignantId");

        migrationBuilder.CreateIndex(
            name: "IX_Affectations_MatiereId",
            table: "Affectations",
            column: "MatiereId");

        migrationBuilder.CreateIndex(
            name: "IX_Classes_FiliereId",
            table: "Classes",
            column: "FiliereId");

        migrationBuilder.CreateIndex(
            name: "IX_Etudiants_ClasseId",
            table: "Etudiants",
            column: "ClasseId");

        migrationBuilder.CreateIndex(
            name: "IX_Etudiants_Matricule",
            table: "Etudiants",
            column: "Matricule",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Filieres_Code",
            table: "Filieres",
            column: "Code",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Matieres_Code",
            table: "Matieres",
            column: "Code",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Notes_EtudiantId",
            table: "Notes",
            column: "EtudiantId");

        migrationBuilder.CreateIndex(
            name: "IX_Notes_MatiereId",
            table: "Notes",
            column: "MatiereId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Absences");

        migrationBuilder.DropTable(
            name: "Affectations");

        migrationBuilder.DropTable(
            name: "Notes");

        migrationBuilder.DropTable(
            name: "Enseignants");

        migrationBuilder.DropTable(
            name: "Etudiants");

        migrationBuilder.DropTable(
            name: "Matieres");

        migrationBuilder.DropTable(
            name: "Classes");

        migrationBuilder.DropTable(
            name: "Filieres");
    }
}
