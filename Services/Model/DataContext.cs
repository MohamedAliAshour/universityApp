using Entities.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Model
{
    public partial class DataContext : DbContext
    {
        public DataContext(DbContextOptions<DataContext> options)
     : base(options)
        {
        }

        public virtual DbSet<Files> Files { get; set; }

        public virtual DbSet<Grad> Grads { get; set; }

        public virtual DbSet<Material> Materials { get; set; }

        public virtual DbSet<Semester> Semesters { get; set; }

        public virtual DbSet<Specialization> Specializations { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //modelBuilder.Entity<Files>(entity =>
            //{
            //    entity.HasKey(e => e.FilesId);

            //    entity.Property(e => e.FilesId).HasColumnName("Files_ID");
            //    entity.Property(e => e.Description)
            //        .IsRequired()
            //        .HasMaxLength(50)
            //        .HasColumnName("description");
            //    entity.Property(e => e.MaterialId).HasColumnName("Material_ID");
            //    entity.Property(e => e.Name)
            //        .IsRequired()
            //        .HasMaxLength(50);

            //    entity.HasOne(d => d.Material).WithMany(p => p.Files)
            //        .HasForeignKey(d => d.MaterialId)
            //        .OnDelete(DeleteBehavior.ClientSetNull)
            //        .HasConstraintName("FK_Files_Material");
            //});

            modelBuilder.Entity<Files>(entity =>
            {
                entity.HasKey(e => e.FilesId);

                entity.Property(e => e.FilesId).HasColumnName("Files_ID");
                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("description");
                entity.Property(e => e.FileGuid)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("File_GUID");
                entity.Property(e => e.FileYear)
                    .IsRequired()
                    .HasMaxLength(10)
                    .HasColumnName("File_Year");
                entity.Property(e => e.MaterialId).HasColumnName("Material_ID");
                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.HasOne(d => d.Material).WithMany(p => p.Files)
                    .HasForeignKey(d => d.MaterialId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Files_Material");
            });

            modelBuilder.Entity<Grad>(entity =>
            {
                entity.ToTable("Grad");

                entity.Property(e => e.GradId).HasColumnName("Grad_ID");
                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(50);
                entity.Property(e => e.Valid)
                    .IsRequired()
                    .HasDefaultValueSql("((1))");
            });

            modelBuilder.Entity<Material>(entity =>
            {
                entity.ToTable("Material");

                entity.Property(e => e.MaterialId).HasColumnName("Material_ID");
                entity.Property(e => e.GradId).HasColumnName("Grad_ID");
                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(50);
                entity.Property(e => e.SemesterId).HasColumnName("Semester_ID");
                entity.Property(e => e.SpecializationId).HasColumnName("Specialization_ID");
                entity.Property(e => e.Valid)
                    .IsRequired()
                    .HasDefaultValueSql("((1))");

                entity.HasOne(d => d.Grad).WithMany(p => p.Material)
                    .HasForeignKey(d => d.GradId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Material_Grad");

                entity.HasOne(d => d.Semester).WithMany(p => p.Material)
                    .HasForeignKey(d => d.SemesterId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Material_Semester");

                entity.HasOne(d => d.Specialization).WithMany(p => p.Material)
                    .HasForeignKey(d => d.SpecializationId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Material_Specialization");
            });

            modelBuilder.Entity<Semester>(entity =>
            {
                entity.ToTable("Semester");

                entity.Property(e => e.SemesterId).HasColumnName("Semester_ID");
                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(50);
                entity.Property(e => e.Valid)
                    .IsRequired()
                    .HasDefaultValueSql("((1))");
            });

            modelBuilder.Entity<Specialization>(entity =>
            {
                entity.ToTable("Specialization");

                entity.Property(e => e.SpecializationId).HasColumnName("Specialization_ID");
                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(50);
                entity.Property(e => e.Valid)
                    .IsRequired()
                    .HasDefaultValueSql("((1))");
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
