// ============================================
// User.cs
// Purpose: Represents a login account in the system.
// Two roles exist: "Company" (posts jobs, reviews
// and hires bids) and "Candidate" (browses jobs and
// submits proposals).
// ============================================

namespace BidProposalSystem.Models
{
    public class User
    {
        public int Id { get; set; }

        // Used to log in — must be unique per account.
        public string Username { get; set; } = string.Empty;

        // Never store plain-text passwords. This holds a
        // one-way hashed version, generated using ASP.NET
        // Core's built-in PasswordHasher when the account
        // is created.
        public string PasswordHash { get; set; } = string.Empty;

        // Either "Company" or "Candidate". Used to control
        // which pages/actions this account is allowed to use.
        public string Role { get; set; } = string.Empty;

        // Optional: a display name shown in the UI once logged in,
        // and used to auto-fill the "Your Name" field when a
        // Candidate submits a bid.
        public string DisplayName { get; set; } = string.Empty;
    }
}