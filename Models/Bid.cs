// ============================================
// Bid.cs
// Purpose: Represents a single Bid (Proposal) submitted
// by a logged-in Candidate for a specific Job.
// ============================================

namespace BidProposalSystem.Models
{
    public enum BidStatus
    {
        Pending,
        Accepted,
        Rejected
    }

    public class Bid
    {
        public int Id { get; set; }

        public int JobId { get; set; }

        [Microsoft.AspNetCore.Mvc.ModelBinding.BindNever]
        [Microsoft.AspNetCore.Mvc.ModelBinding.Validation.ValidateNever]
        public Job Job { get; set; } = null!;

        // ------------------------------------------------
        // Replaces the old free-text InternName field.
        // Now every bid is tied to the actual logged-in
        // Candidate account that submitted it — set by the
        // controller from the authenticated user, never
        // typed in by hand. This also makes the anti-spam
        // check more reliable, since it's based on a real
        // account instead of a name someone could fake.
        // ------------------------------------------------
        public int CandidateId { get; set; }

        [Microsoft.AspNetCore.Mvc.ModelBinding.BindNever]
        [Microsoft.AspNetCore.Mvc.ModelBinding.Validation.ValidateNever]
        public User Candidate { get; set; } = null!;

        public string CoverLetter { get; set; } = string.Empty;
        public string EstimatedTimeline { get; set; } = string.Empty;
        public decimal ExpectedBudget { get; set; }
        public string PortfolioLink { get; set; } = string.Empty;
        public string PreviousProjects { get; set; } = string.Empty;

        public BidStatus Status { get; set; } = BidStatus.Pending;
        public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
    }
}