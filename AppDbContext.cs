using EFCoreFluentApi.Etities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace EFCoreFluentApi
{
    public class AppDbContext : DbContext
    {
        public DbSet<Student> Students { get; set; }
        public DbSet<Group> Groups { get; set; }

        private readonly string _connectionString = null!;

        //public AppDbContext()
        //{
        //    var config = new ConfigurationBuilder().AddJsonFile("appconfig.json").Build();

        //    _connectionString = config.GetConnectionString("DefaultConnection");
        //}

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);

            optionsBuilder.UseSqlServer("Data Source=DESKTOP-H9M0552\\TESTIK;Initial Catalog=Probka;Integrated Security=True;Persist Security Info=False;Pooling=False;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=True;Command Timeout=0");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Student>()
                .Property(s => s.Email)
                .HasColumnType("NVARCHAR")
                .HasMaxLength(50);

            // Email NVARCHAR(50) NOT NULL UNIQUE
            modelBuilder.Entity<Student>()
                .HasIndex(nameof(Student.Email))
                .IsUnique();

            modelBuilder.Entity<Group>()
                .Property(g => g.Name)
                .HasColumnType("NVARCHAR")
                .HasMaxLength(10);

            modelBuilder.Entity<Group>()
                .HasIndex(nameof(Group.Name))
                .IsUnique();

            modelBuilder.Entity<Student>().ToTable(s => s.HasCheckConstraint("CK_Email_Pattern", "[Email] LIKE '%@%'"));
            modelBuilder.Entity<Student>().ToTable(s => s.HasCheckConstraint("CK_FirstName_NotEmpty", "[FirstName] <> ''"));
            modelBuilder.Entity<Student>().ToTable(s => s.HasCheckConstraint("CK_LastName_NotEmpty", "LEN(LastName) > 0"));

            modelBuilder.Entity<Student>()
             .Property(s => s.Scholarship)
             .HasColumnType("decimal(6,2)");

            //modelBuilder.Entity<Student>(builder =>
            //{
            //    builder.Property(s => s.StudyForm).HasConversion<string>();
            //    builder.ToTable(s => s.HasCheckConstraint("CK_StudyForm", "[StudyForm] IN ('Online', 'Offline', 'Hybrid')"));
            //    builder.Property(s => s.RegistrationDT).HasDefaultValueSql("GETDATE()");
            //});
        }
    }
}

