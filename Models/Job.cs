// ============================================
// Job.cs
// Purpose: Represents a "Job" posted by a company
// on the freelancing platform. Interns submit Bids
// (proposals) against a specific Job.
//
// This is a minimal version of the Job model —
// just enough for the Bidding/Proposal system to
// function. The actual "Job Posting" feature is
// likely owned by another teammate in Group 87,
// so this model may later be extended or replaced
// by their fuller version, as long as the core
// fields (Id, Title, IsClosed) stay compatible.
// ============================================

namespace BidProposalSystem.Models   // Groups this class under our project's "Models" namespace, so it can be found via BidProposalSystem.Models.Job
{
    // The 'Job' class itself. In Entity Framework Core,
    // a plain C# class like this is called an "Entity" —
    // EF Core will automatically turn it into a database
    // table named "Jobs" (pluralized) once we register it.
    public class Job
    {
        // Primary Key (unique identifier for each job).
        // EF Core automatically recognizes a property named
        // "Id" as the primary key and auto-increments it
        // in the database (1, 2, 3, ...).
        public int Id { get; set; }

        // The job's title, e.g. "Build a logo design".
        // "= string.Empty" gives it a default value of ""
        // instead of null, avoiding null-reference issues.
        public string Title { get; set; } = string.Empty;

        // A longer description of what the job involves.
        // Same default-value reasoning as Title.
        public string Description { get; set; } = string.Empty;

        // Tracks whether this job has been closed —
        // meaning a company already "Hired" a winning bid.
        // Defaults to false (job is open) when a new Job is created.
        public bool IsClosed { get; set; } = false;

        // ------------------------------------------------
        // Navigation Property
        // This isn't a column in the database — it tells
        // Entity Framework Core that ONE Job can be linked
        // to MANY Bid records (a "one-to-many" relationship).
        // EF Core uses this to automatically fetch all bids
        // tied to a job when we ask for them (e.g. job.Bids).
        //
        // "= new List<Bid>()" initializes it as an empty list
        // by default, so it's never null before bids are added.
        // ------------------------------------------------
        public List<Bid> Bids { get; set; } = new List<Bid>();
    }
}






// Quick summary of what this file's role is in the bigger picture: it defines the shape of a "Job" row in your database, and sets up the relationship so that later, when you write job.Bids, EF Core automatically knows to fetch every Bid connected to that specific job.