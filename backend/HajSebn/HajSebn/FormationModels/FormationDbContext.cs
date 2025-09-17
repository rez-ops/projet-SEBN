using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace HajSebn.FormationModels;

public partial class FormationDbContext : DbContext
{
    public FormationDbContext()
    {
    }

    public FormationDbContext(DbContextOptions<FormationDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Formateur> Formateurs { get; set; }

    public virtual DbSet<Niveau> Niveaus { get; set; }

    public virtual DbSet<Operateur> Operateurs { get; set; }

    public virtual DbSet<Preuveformation> Preuveformations { get; set; }

    public virtual DbSet<Preuveoperateur> Preuveoperateurs { get; set; }

    public virtual DbSet<Shift> Shifts { get; set; }

    public virtual DbSet<Themeformation> Themeformations { get; set; }

    public virtual DbSet<Zone> Zones { get; set; }

    /*protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=formationdb;Username=houssem;Password=rezguihoussem");*/

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Formateur>(entity =>
        {
            entity.HasKey(e => e.Matricule).HasName("formateur_pkey");

            entity.ToTable("formateur");

            entity.HasIndex(e => e.Login, "formateur_login_key").IsUnique();

            entity.Property(e => e.Matricule)
                .ValueGeneratedNever()
                .HasColumnName("matricule");
            entity.Property(e => e.Idshift).HasColumnName("idshift");
            entity.Property(e => e.Login)
                .HasMaxLength(50)
                .HasColumnName("login");
            entity.Property(e => e.Motdepasse)
                .HasMaxLength(255)
                .HasColumnName("motdepasse");
            entity.Property(e => e.Nom)
                .HasMaxLength(100)
                .HasColumnName("nom");
            entity.Property(e => e.Prenom)
                .HasMaxLength(100)
                .HasColumnName("prenom");
            entity.Property(e => e.Role)
                .HasMaxLength(20)
                .HasColumnName("role");

            entity.HasOne(d => d.IdshiftNavigation).WithMany(p => p.Formateurs)
                .HasForeignKey(d => d.Idshift)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("formateur_idshift_fkey");
        });

        modelBuilder.Entity<Niveau>(entity =>
        {
            entity.HasKey(e => e.Idniveau).HasName("niveau_pkey");

            entity.ToTable("niveau");

            entity.HasIndex(e => e.Nomniveau, "niveau_nomniveau_key").IsUnique();

            entity.Property(e => e.Idniveau).HasColumnName("idniveau");
            entity.Property(e => e.Nomniveau)
                .HasMaxLength(50)
                .HasColumnName("nomniveau");
        });

        modelBuilder.Entity<Operateur>(entity =>
        {
            entity.HasKey(e => e.Matricule).HasName("operateur_pkey");

            entity.ToTable("operateur");

            entity.Property(e => e.Matricule)
                .ValueGeneratedNever()
                .HasColumnName("matricule");
            entity.Property(e => e.Idshift).HasColumnName("idshift");
            entity.Property(e => e.Nom)
                .HasMaxLength(100)
                .HasColumnName("nom");
            entity.Property(e => e.Prenom)
                .HasMaxLength(100)
                .HasColumnName("prenom");

            entity.HasOne(d => d.IdshiftNavigation).WithMany(p => p.Operateurs)
                .HasForeignKey(d => d.Idshift)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("operateur_idshift_fkey");
        });

        modelBuilder.Entity<Preuveformation>(entity =>
        {
            entity.HasKey(e => e.Idpreuve).HasName("preuveformation_pkey");

            entity.ToTable("preuveformation");

            entity.Property(e => e.Idpreuve).HasColumnName("idpreuve");
            entity.Property(e => e.Createur).HasColumnName("createur");
            entity.Property(e => e.Datecreation)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("datecreation");
            entity.Property(e => e.Idtheme).HasColumnName("idtheme");
            entity.Property(e => e.Idzone).HasColumnName("idzone");
            entity.Property(e => e.Nompreuve)
                .HasMaxLength(150)
                .HasColumnName("nompreuve");

            entity.HasOne(d => d.CreateurNavigation).WithMany(p => p.Preuveformations)
                .HasForeignKey(d => d.Createur)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("preuveformation_createur_fkey");

            entity.HasOne(d => d.IdthemeNavigation).WithMany(p => p.Preuveformations)
                .HasForeignKey(d => d.Idtheme)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("preuveformation_idtheme_fkey");

            entity.HasOne(d => d.IdzoneNavigation).WithMany(p => p.Preuveformations)
                .HasForeignKey(d => d.Idzone)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("preuveformation_idzone_fkey");
        });

        modelBuilder.Entity<Preuveoperateur>(entity =>
        {
            entity.HasKey(e => new { e.Matriculeoperateur, e.Idpreuve, e.Idniveau }).HasName("preuveoperateur_pkey");

            entity.ToTable("preuveoperateur");

            entity.Property(e => e.Matriculeoperateur).HasColumnName("matriculeoperateur");
            entity.Property(e => e.Idpreuve).HasColumnName("idpreuve");
            entity.Property(e => e.Idniveau).HasColumnName("idniveau");
            entity.Property(e => e.Datepassage)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("datepassage");
            entity.Property(e => e.Valide)
                .HasDefaultValue(false)
                .HasColumnName("valide");

            entity.HasOne(d => d.IdniveauNavigation).WithMany(p => p.Preuveoperateurs)
                .HasForeignKey(d => d.Idniveau)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("preuveoperateur_idniveau_fkey");

            entity.HasOne(d => d.IdpreuveNavigation).WithMany(p => p.Preuveoperateurs)
                .HasForeignKey(d => d.Idpreuve)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("preuveoperateur_idpreuve_fkey");

            entity.HasOne(d => d.MatriculeoperateurNavigation).WithMany(p => p.Preuveoperateurs)
                .HasForeignKey(d => d.Matriculeoperateur)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("preuveoperateur_matriculeoperateur_fkey");
        });

        modelBuilder.Entity<Shift>(entity =>
        {
            entity.HasKey(e => e.Idshift).HasName("shift_pkey");

            entity.ToTable("shift");

            entity.HasIndex(e => e.Nomshift, "shift_nomshift_key").IsUnique();

            entity.Property(e => e.Idshift).HasColumnName("idshift");
            entity.Property(e => e.Nomshift)
                .HasMaxLength(50)
                .HasColumnName("nomshift");
        });

        modelBuilder.Entity<Themeformation>(entity =>
        {
            entity.HasKey(e => e.Idtheme).HasName("themeformation_pkey");

            entity.ToTable("themeformation");

            entity.HasIndex(e => e.Nomtheme, "themeformation_nomtheme_key").IsUnique();

            entity.Property(e => e.Idtheme).HasColumnName("idtheme");
            entity.Property(e => e.Nomtheme)
                .HasMaxLength(100)
                .HasColumnName("nomtheme");
        });

        modelBuilder.Entity<Zone>(entity =>
        {
            entity.HasKey(e => e.Idzone).HasName("zone_pkey");

            entity.ToTable("zone");

            entity.HasIndex(e => e.Nomzone, "zone_nomzone_key").IsUnique();

            entity.Property(e => e.Idzone).HasColumnName("idzone");
            entity.Property(e => e.Nomzone)
                .HasMaxLength(100)
                .HasColumnName("nomzone");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
