using CompetitionCatalogMini.Data11.Entities;
using Microsoft.EntityFrameworkCore;

namespace CompetitionCatalogMini1111.Data
{
    public class CompetitionDbContext : DbContext
    {
        public CompetitionDbContext(DbContextOptions<CompetitionDbContext> options)
            : base(options) { }

        public DbSet<Competition> Competitions => Set<Competition>();
        public DbSet<Participant> Participants => Set<Participant>();
        public DbSet<Registration> Registrations => Set<Registration>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Competition>(entity =>
            {
                entity.HasKey(c => c.CompetitionId);

                entity.Property(c => c.Title)
                    .IsRequired()
                    .HasMaxLength(200);

                entity.Property(c => c.Description)
                    .HasMaxLength(1000);

                entity.Property(c => c.StartDate)
                    .IsRequired();

                entity.Property(c => c.EndDate)
                    .IsRequired();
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

                // Unique index for Email
                entity.HasIndex(p => p.Email)
                    .IsUnique();

                entity.Property(p => p.SchoolOrOrganization)
                    .HasMaxLength(150);
            });

            modelBuilder.Entity<Registration>(entity =>
            {
                entity.HasKey(r => r.RegistrationId);

                entity.Property(r => r.RegistrationDate)
                    .IsRequired();

                entity.Property(r => r.Score)
                    .IsRequired(false);

                entity.Property(r => r.Rank)
                    .IsRequired(false);

                entity.HasOne(r => r.Competition)
                    .WithMany(c => c.Registrations)
                    .HasForeignKey(r => r.CompetitionId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(r => r.Participant)
                    .WithMany(p => p.Registrations)
                    .HasForeignKey(r => r.ParticipantId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
