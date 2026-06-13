using BloodWebsite.Models;
using Microsoft.EntityFrameworkCore;

namespace BloodWebsite.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Register> Registers { get; set; }
        public DbSet<BloodRequest> BloodRequests { get; set; }
        public DbSet<RequestParticipant> RequestParticipants { get; set; }
        public DbSet<RequestStatusHistory> RequestStatusHistories { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ── Precision configs ──────────────────────────────────────

            modelBuilder.Entity<Register>()
                .Property(x => x.Latitude).HasPrecision(18, 6);

            modelBuilder.Entity<Register>()
                .Property(x => x.Longitude).HasPrecision(18, 6);

            modelBuilder.Entity<BloodRequest>()
                .Property(x => x.Latitude).HasPrecision(18, 6);

            modelBuilder.Entity<BloodRequest>()
                .Property(x => x.Longitude).HasPrecision(18, 6);

            modelBuilder.Entity<RequestParticipant>()
                .Property(x => x.DistanceKm).HasPrecision(10, 2);

            // ── BloodRequest relationships ─────────────────────────────

            // BloodRequest → RequestedByUser
            modelBuilder.Entity<BloodRequest>()
                .HasOne(r => r.RequestedByUser)
                .WithMany(u => u.RequestedBloods)
                .HasForeignKey(r => r.RequestedByUserId)
                .OnDelete(DeleteBehavior.Restrict); // ← no cascade

            // BloodRequest → PrimaryDonor
            modelBuilder.Entity<BloodRequest>()
                .HasOne(r => r.PrimaryDonor)
                .WithMany(u => u.AcceptedBloodRequests)
                .HasForeignKey(r => r.PrimaryDonorId)
                .OnDelete(DeleteBehavior.Restrict); // ← no cascade

            // ── RequestParticipant relationships ──────────────────────

            // RequestParticipant → BloodRequest
            modelBuilder.Entity<RequestParticipant>()
                .HasOne(p => p.BloodRequest)
                .WithMany(r => r.Participants)
                .HasForeignKey(p => p.RequestId)
                .OnDelete(DeleteBehavior.Restrict); // ← no cascade

            // RequestParticipant → Donor (Register)
            modelBuilder.Entity<RequestParticipant>()
                .HasOne(p => p.Donor)
                .WithMany(u => u.Participations)
                .HasForeignKey(p => p.DonorUserId)
                .OnDelete(DeleteBehavior.Restrict); // ← no cascade

            // ── RequestStatusHistory relationships ────────────────────

            // RequestStatusHistory → BloodRequest
            modelBuilder.Entity<RequestStatusHistory>()
                .HasOne(h => h.BloodRequest)
                .WithMany(r => r.StatusHistories)
                .HasForeignKey(h => h.RequestId)
                .OnDelete(DeleteBehavior.Restrict); // ← no cascade

            // RequestStatusHistory → UpdatedByUser
            modelBuilder.Entity<RequestStatusHistory>()
                .HasOne(h => h.UpdatedByUser)
                .WithMany()
                .HasForeignKey(h => h.UpdatedByUserId)
                .OnDelete(DeleteBehavior.Restrict); // ← no cascade
        }
    }
}