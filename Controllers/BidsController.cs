using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BidProposalSystem.Data;
using BidProposalSystem.Models;

namespace BidProposalSystem.Controllers
{
    [Authorize(Roles = "Candidate")]
    public class BidsController : Controller
    {
        private readonly AppDbContext _context;

        public BidsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: /Bids/Submit/1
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
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Submit(Bid bid)
        {
            if (!User.Identity?.IsAuthenticated ?? true)
            {
                return Challenge();
            }

            var candidateUsername = User.Identity?.Name;
            if (string.IsNullOrEmpty(candidateUsername))
            {
                return Challenge();
            }

            var candidate = await _context.Users
                .FirstOrDefaultAsync(u => u.Username == candidateUsername && u.Role == "Candidate");

            if (candidate == null)
            {
                return Forbid();
            }

            bid.CandidateId = candidate.Id;
            bid.Candidate = candidate;

            var existingBids = await _context.Bids
                .Where(b => b.JobId == bid.JobId && b.CandidateId == candidate.Id)
                .ToListAsync();

            if (existingBids.Any())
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

        private static string? GetInternIdentifier(Bid bid)
        {
            var candidateNames = new[] { "InternName", "BidderName", "Name", "ApplicantName", "FullName" };
            var type = bid.GetType();

            foreach (var candidateName in candidateNames)
            {
                var property = type.GetProperty(candidateName);
                if (property != null)
                {
                    return property.GetValue(bid)?.ToString();
                }
            }

            return null;
        }

        // GET: /Bids/Confirmation
        public IActionResult Confirmation()
        {
            return View();
        }

        // GET: /Bids/CompanyView/1
        public async Task<IActionResult> CompanyView(int id, string sortBy)
        {
            var job = await _context.Jobs.FindAsync(id);
            if (job == null)
            {
                return NotFound();
            }

            var bidsQuery = _context.Bids.Where(b => b.JobId == id);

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

        // POST: /Bids/Hire/5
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