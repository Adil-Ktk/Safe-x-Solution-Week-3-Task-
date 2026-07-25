// ============================================
// CompanyController.cs
// Purpose: Landing page for the Company role after
// login — a simple dashboard linking to "Post a New
// Job" and "View Applicants".
// ============================================

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BidProposalSystem.Controllers
{
    // [Authorize(Roles = "Company")] here on the whole class
    // means EVERY action in this controller requires the
    // logged-in user to have the "Company" role — no need
    // to repeat the attribute on each individual method.
    [Authorize(Roles = "Company")]
    public class CompanyController : Controller
    {
        // GET: /Company/Dashboard
        public IActionResult Dashboard() => View();
    }
}