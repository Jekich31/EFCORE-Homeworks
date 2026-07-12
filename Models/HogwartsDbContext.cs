using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace ConsoleApp4.Models {

    public partial class HogwartsDbContext : DbContext
    {
        public HogwartsDbContext()
        {
        }

        public HogwartsDbContext(DbContextOptions<HogwartsDbContext> options)
            : base(options)
        {
        }

        public virtual DbSet<HousePoint> HousePoints { get; set; }

        public virtual DbSet<Subject> Subjects { get; set; }

        public virtual DbSet<Wand> Wands { get; set; }

        public virtual DbSet<Wizard> Wizards { get; set; }
        public DbSet<WizardWandInfo> WizardWands { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) {
            if (!optionsBuilder.IsConfigured) {
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
            => optionsBuilder.UseSqlServer("Data Source=DESKTOP-Q15VTC6\\SQLEXPRESS;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False;Command Timeout=30; database=HogwartsDB");
            }
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<HousePoint>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK__HousePoi__3214EC07DEDE5BE4");

                entity.Property(e => e.DateRecorded)
                    .HasDefaultValueSql("(getdate())")
                    .HasColumnType("datetime");
                entity.Property(e => e.WizardId).HasColumnName("WizardID");

                entity.HasOne(d => d.Subject).WithMany(p => p.HousePoints)
                    .HasForeignKey(d => d.SubjectId)
                    .HasConstraintName("FK__HousePoin__Subje__66603565");

                entity.HasOne(d => d.Wizard).WithMany(p => p.HousePoints)
                    .HasForeignKey(d => d.WizardId)
                    .HasConstraintName("FK__HousePoin__Wizar__656C112C");
            });

            modelBuilder.Entity<Subject>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK__Subjects__3214EC078CA34AD8");

                entity.Property(e => e.Name).HasMaxLength(100);
                entity.Property(e => e.Teacher).HasMaxLength(100);
            });

            modelBuilder.Entity<Wand>(entity =>
            {
                entity.HasKey(e => e.WandId).HasName("PK__Wands__BB49E3C8EBC8F560");

                entity.HasIndex(e => e.WizardId, "UQ_Wands_WizardID").IsUnique();

                entity.Property(e => e.CoreMaterial).HasMaxLength(100);
                entity.Property(e => e.Length).HasColumnType("decimal(4, 1)");
                entity.Property(e => e.WizardId).HasColumnName("WizardID");
            });

            modelBuilder.Entity<Wizard>(entity =>
            {
                entity.HasKey(e => e.WizardId).HasName("PK__Wizards__EB46AA852B9B7841");

                entity.Property(e => e.BloodStatus)
                    .HasMaxLength(30)
                    .HasDefaultValue("Unknown", "DF_Wizards_BloodStatus");
                entity.Property(e => e.House).HasMaxLength(50);
                entity.Property(e => e.Name).HasMaxLength(100);
            });
            modelBuilder.Entity<WizardWandInfo>(entity =>
            {
                entity.HasNoKey();
                entity.ToView("vw_WizardWands");
            });
            modelBuilder.Entity<Wizard>()
            .HasIndex(w => w.Name)
            .IsUnique();
            OnModelCreatingPartial(modelBuilder);

        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}