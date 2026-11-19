using CompetitionCatalogMini1111.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace CompetitionCatalogMini1111.Data
{
    public class CompetitionDbContext : DbContext
    {
        public CompetitionDbContext(DbContextOptions<CompetitionDbContext> options)
            : base(options)
        {
        }

        public DbSet<Subject> Subjects => Set<Subject>();
        public DbSet<Competition> Competitions => Set<Competition>();
        public DbSet<Participant> Participants => Set<Participant>();
        public DbSet<Registration> Registrations => Set<Registration>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Subject>(entity =>
            {
                entity.HasKey(s => s.SubjectId);

                entity.Property(s => s.Name)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.HasIndex(s => s.Name).IsUnique();
            });

            modelBuilder.Entity<Competition>(entity =>
            {
                entity.HasKey(c => c.CompetitionId);

                entity.Property(c => c.Name)
                    .IsRequired()
                    .HasMaxLength(200);

                entity.Property(c => c.Date)
                    .IsRequired()
                    .HasColumnType("date");

                entity.Property(c => c.Location)
                    .IsRequired()
                    .HasMaxLength(150);

                entity.Property(c => c.Description)
                    .HasMaxLength(1000);

                // Индекс за по-бързо търсене по име
                entity.HasIndex(c => c.Name);

                // One Subject has many Competitions
                entity.HasOne(c => c.Subject)
                    .WithMany(s => s.Competitions)
                    .HasForeignKey(c => c.SubjectId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            modelBuilder.Entity<Participant>(entity =>
            {
                entity.HasKey(p => p.ParticipantId);

                entity.Property(p => p.FullName)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(p => p.Email)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.HasIndex(p => p.Email).IsUnique();

                entity.Property(p => p.School)
                    .HasMaxLength(150);
            });

            modelBuilder.Entity<Registration>(entity =>
            {
                // Съставен първичен ключ – един участник се записва само веднъж за дадено състезание
                entity.HasKey(r => new { r.CompetitionId, r.ParticipantId });

                // One Competition has many Registrations
                entity.HasOne(r => r.Competition)
                    .WithMany(c => c.Registrations)
                    .HasForeignKey(r => r.CompetitionId)
                    .OnDelete(DeleteBehavior.Cascade);

                // One Participant has many Registrations
                entity.HasOne(r => r.Participant)
                    .WithMany(p => p.Registrations)
                    .HasForeignKey(r => r.ParticipantId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
