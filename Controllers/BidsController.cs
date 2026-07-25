// ============================================
// BidsController.cs
// Purpose: Handles all the logic for the Bidding/
// Proposal system — submitting a bid (as a logged-in
// Candidate), viewing bids for a job (Company only),
// and hiring a winning bid (Company only).
// ============================================

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BidProposalSystem.Data;
using BidProposalSystem.Models;

namespace BidProposalSystem.Controllers
{
    public class BidsController : Controller
    {
        private readonly AppDbContext _context;

        public BidsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: /Bids/Submit/{id} — only logged-in Candidates can bid
        [Authorize(Roles = "Candidate")]
        [HttpGet]
        public async Task<IActionResult> Submit(int id)
        {
            var job = await _context.Jobs.FindAsync(id);
            if (job == null)
            {
                return NotFound();
            }

            ViewBag.Job = job;
            return View();
        }

        // POST: /Bids/Submit
        [Authorize(Roles = "Candidate")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Submit(Bid bid)
        {
            // ------------------------------------------------
            // The CandidateId is NEVER taken from the submitted
            // form — it's read directly from the logged-in
            // user's authentication cookie. This closes off any
            // possibility of one candidate submitting a bid
            // "as" another candidate by tampering with form data.
            // ------------------------------------------------
            var username = User.Identity?.Name;
            var candidate = await _context.Users.FirstOrDefaultAsync(u => u.Username == username);
            if (candidate == null)
            {
                return Unauthorized();
            }
            bid.CandidateId = candidate.Id;

            // Anti-spam rule: one bid per candidate per job.
            bool alreadyBid = await _context.Bids
                .AnyAsync(b => b.JobId == bid.JobId && b.CandidateId == bid.CandidateId);

            if (alreadyBid)
            {
                ModelState.AddModelError("", "You have already submitted a proposal for this job.");
                ViewBag.Job = await _context.Jobs.FindAsync(bid.JobId);
                return View(bid);
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Job = await _context.Jobs.FindAsync(bid.JobId);
                return View(bid);
            }

            _context.Bids.Add(bid);
            await _context.SaveChangesAsync();

            return RedirectToAction("Confirmation");
        }

        [Authorize(Roles = "Candidate")]
        public IActionResult Confirmation() => View();

        // GET: /Bids/CompanyView/{id} — Company only
        [Authorize(Roles = "Company")]
        public async Task<IActionResult> CompanyView(int id, string sortBy)
        {
            var job = await _context.Jobs.FindAsync(id);
            if (job == null)
            {
                return NotFound();
            }

            // Include(b => b.Candidate) eagerly loads each bid's
            // linked User record, so the view can display the
            // candidate's DisplayName without extra queries.
            var bidsQuery = _context.Bids
                .Include(b => b.Candidate)
                .Where(b => b.JobId == id);

            bidsQuery = sortBy switch
            {
                "budget" => bidsQuery.OrderBy(b => b.ExpectedBudget),
                "timeline" => bidsQuery.OrderBy(b => b.EstimatedTimeline),
                _ => bidsQuery.OrderByDescending(b => b.SubmittedAt)
            };

            ViewBag.Job = job;
            var bids = await bidsQuery.ToListAsync();
            return View(bids);
        }

        // POST: /Bids/Hire/{id} — Company only
        [Authorize(Roles = "Company")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Hire(int id)
        {
            var winningBid = await _context.Bids
                .Include(b => b.Job)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (winningBid == null)
            {
                return NotFound();
            }

            var allBidsForJob = await _context.Bids
                .Where(b => b.JobId == winningBid.JobId)
                .ToListAsync();

            foreach (var bid in allBidsForJob)
            {
                bid.Status = (bid.Id == winningBid.Id) ? BidStatus.Accepted : BidStatus.Rejected;
            }

            winningBid.Job.IsClosed = true;

            await _context.SaveChangesAsync();

            return RedirectToAction("CompanyView", new { id = winningBid.JobId });
        }
    }
}