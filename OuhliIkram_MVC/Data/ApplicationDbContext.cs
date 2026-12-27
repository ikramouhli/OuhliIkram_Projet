using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using OuhliIkram_MVC.Entity;

namespace OuhliIkram_MVC.Data;

/// <summary>
/// Contexte EF Core de l'application.
/// Gère les tables métier + les tables Identity (utilisateurs et rôles).
/// Configure les relations, les index uniques et les contraintes de base.
/// </summary>
public class ApplicationDbContext : IdentityDbContext<IdentityUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Filiere> Filieres => Set<Filiere>();
    public DbSet<Classe> Classes => Set<Classe>();
    public DbSet<Etudiant> Etudiants => Set<Etudiant>();
    public DbSet<Enseignant> Enseignants => Set<Enseignant>();
    public DbSet<Matiere> Matieres => Set<Matiere>();
    public DbSet<Affectation> Affectations => Set<Affectation>();
    public DbSet<Note> Notes => Set<Note>();
    public DbSet<Absence> Absences => Set<Absence>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ---------- Filiere ----------
        modelBuilder.Entity<Filiere>(entity =>
        {
            entity.HasIndex(f => f.Code).IsUnique();
        });

        // ---------- Classe ----------
        modelBuilder.Entity<Classe>(entity =>
        {
            entity.HasOne(c => c.Filiere)
                  .WithMany(f => f.Classes)
                  .HasForeignKey(c => c.FiliereId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // ---------- Etudiant ----------
        modelBuilder.Entity<Etudiant>(entity =>
        {
            entity.HasIndex(e => e.Matricule).IsUnique();

            entity.HasOne(e => e.Classe)
                  .WithMany(c => c.Etudiants)
                  .HasForeignKey(e => e.ClasseId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // ---------- Matiere ----------
        modelBuilder.Entity<Matiere>(entity =>
        {
            entity.HasIndex(m => m.Code).IsUnique();

            // Contrainte CHECK : coefficient strictement supérieur à 0.
            entity.ToTable(t => t.HasCheckConstraint("CK_Matiere_Coefficient", "[Coefficient] > 0"));
        });

        // ---------- Affectation ----------
        modelBuilder.Entity<Affectation>(entity =>
        {
            // Un seul enseignant par matière et par classe.
            entity.HasIndex(a => new { a.ClasseId, a.MatiereId }).IsUnique();

            entity.HasOne(a => a.Classe)
                  .WithMany(c => c.Affectations)
                  .HasForeignKey(a => a.ClasseId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(a => a.Matiere)
                  .WithMany(m => m.Affectations)
                  .HasForeignKey(a => a.MatiereId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(a => a.Enseignant)
                  .WithMany(e => e.Affectations)
                  .HasForeignKey(a => a.EnseignantId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // ---------- Note ----------
        modelBuilder.Entity<Note>(entity =>
        {
            entity.Property(n => n.Valeur).HasPrecision(5, 2);

            // Contrainte CHECK : note entre 0 et 20.
            entity.ToTable(t => t.HasCheckConstraint("CK_Note_Valeur", "[Valeur] >= 0 AND [Valeur] <= 20"));

            entity.HasOne(n => n.Etudiant)
                  .WithMany(e => e.Notes)
                  .HasForeignKey(n => n.EtudiantId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(n => n.Matiere)
                  .WithMany(m => m.Notes)
                  .HasForeignKey(n => n.MatiereId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // ---------- Absence ----------
        modelBuilder.Entity<Absence>(entity =>
        {
            entity.HasOne(a => a.Etudiant)
                  .WithMany(e => e.Absences)
                  .HasForeignKey(a => a.EtudiantId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(a => a.Matiere)
                  .WithMany(m => m.Absences)
                  .HasForeignKey(a => a.MatiereId)
                  .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
