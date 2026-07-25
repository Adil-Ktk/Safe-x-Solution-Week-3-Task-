// ============================================
// AppDbContext.cs
// Purpose: This is the bridge between our C# models
// (Job, Bid, User) and the actual SQL Server database.
// ============================================

using Microsoft.EntityFrameworkCore;
using BidProposalSystem.Models;

namespace BidProposalSystem.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Job> Jobs { get; set; }
        public DbSet<Bid> Bids { get; set; }
        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Job>()
                .Property(j => j.Id)
                .ValueGeneratedOnAdd();

            modelBuilder.Entity<Bid>()
                .Property(b => b.Id)
                .ValueGeneratedOnAdd();

            // Usernames must be unique across all accounts.
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Username)
                .IsUnique();

            // ------------------------------------------------
            // Explicitly configures the Bid → User (Candidate)
            // relationship. Without this, EF Core might get
            // confused about which foreign key to use, since
            // Bid now references User via CandidateId.
            //
            // .OnDelete(DeleteBehavior.Restrict) means: if
            // someone tried to delete a Candidate account that
            // still has bids, SQL Server will block that delete
            // rather than silently wiping out bid history.
            // ------------------------------------------------
            modelBuilder.Entity<Bid>()
                .HasOne(b => b.Candidate)
                .WithMany()
                .HasForeignKey(b => b.CandidateId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}