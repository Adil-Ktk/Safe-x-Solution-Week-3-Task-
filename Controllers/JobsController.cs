// ============================================
// JobsController.cs
// Purpose: Handles job listing (for Candidates)
// and job creation (for Company only).
// ============================================

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BidProposalSystem.Data;
using BidProposalSystem.Models;

namespace BidProposalSystem.Controllers
{
    public class JobsController : Controller
    {
        private readonly AppDbContext _context;

        public JobsController(AppDbContext context)
        {
            _context = context;
        }

        // ------------------------------------------------
        // GET: /Jobs/JobList
        // Shows all OPEN jobs to Candidates, each with an
        // "Apply" button linking to the existing Submit form.
        // Requires login as any authenticated user; further
        // restricted to Candidates specifically.
        // ------------------------------------------------
        [Authorize(Roles = "Candidate")]
        public async Task<IActionResult> JobList()
        {
            var openJobs = await _context.Jobs
                .Where(j => !j.IsClosed)
                .OrderByDescending(j => j.Id)
                .ToListAsync();

            return View(openJobs);
        }

        // ------------------------------------------------
        // GET: /Jobs/Create
        // Shows the "Post a New Job" form. Company role only —
        // [Authorize(Roles = "Company")] blocks this at the
        // server level even if a Candidate directly types the URL.
        // ------------------------------------------------
        [Authorize(Roles = "Company")]
        [HttpGet]
        public IActionResult Create() => View();

        [Authorize(Roles = "Company")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Job job)
        {
            if (!ModelState.IsValid)
            {
                return View(job);
            }

            _context.Jobs.Add(job);
            await _context.SaveChangesAsync();

            return RedirectToAction("Dashboard", "Company");
        }

        // ------------------------------------------------
        // GET: /Jobs/SelectForReview
        // Shows the Company a list of ALL jobs (open and closed)
        // so they can pick one to view its applicants.
        // ------------------------------------------------
        [Authorize(Roles = "Company")]
        public async Task<IActionResult> SelectForReview()
        {
            var allJobs = await _context.Jobs
                .OrderByDescending(j => j.Id)
                .ToListAsync();

            return View(allJobs);
        }
    }
}