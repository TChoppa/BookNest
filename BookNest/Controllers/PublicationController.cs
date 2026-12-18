using BookNest.DTO;
using BookNest.IServices;
using BookNest.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookNest.Controllers
{
    [Authorize]
    [AutoValidateAntiforgeryToken]
    public class PublicationController : Controller
    {
        private const string Reviewers = "Librarian,Admin";
        private readonly IPublicationService _publicationService;

        public PublicationController(IPublicationService publicationService)
        {
            _publicationService = publicationService;
        }

        // approved books, visible to everyone who is signed in
        public async Task<IActionResult> Index([FromServices] ISalesService salesService)
        {
            var purchases = await salesService.GetPurchasesAsync(User.Identity!.Name!);
            // latest request per book decides which button is shown
            ViewBag.MyPurchases = purchases.GroupBy(s => s.PublicationId)
                .ToDictionary(group => group.Key, group => group.First().Status);
            return View(User.IsInRole("Admin")
                ? await _publicationService.GetAllAsync()
                : await _publicationService.GetApprovedAsync());
        }

        [Authorize(Roles = "Student")]
        public async Task<IActionResult> Mine() => View(await _publicationService.GetByAuthorAsync(User.Identity!.Name!));

        [HttpGet]
        [Authorize(Roles = "Student")]
        public IActionResult Create() => View(new PublicationSubmitDto());

        [HttpPost]
        [Authorize(Roles = "Student")]
        [RequestSizeLimit(25 * 1024 * 1024)]
        public async Task<IActionResult> Create(PublicationSubmitDto dto)
        {
            if (ModelState.IsValid)
            {
                var error = await _publicationService.SubmitAsync(User.Identity!.Name!, dto);
                if (error == null)
                {
                    TempData["Message"] = "Your book was submitted. It will be listed once the librarian approves it.";
                    return RedirectToAction(nameof(Mine));
                }
                ModelState.AddModelError(string.Empty, error);
            }
            return View(dto);
        }

        [HttpGet]
        [Authorize(Roles = "Librarian")]
        public async Task<IActionResult> GetPendingCount()
        {
            var counts = await _publicationService.GetStatusCountsAsync(null);
            return Ok(counts.GetValueOrDefault(Publication.Pending));
        }

        [Authorize(Roles = Reviewers)]
        public async Task<IActionResult> Review() => View(await _publicationService.GetPendingAsync());

        [HttpPost]
        [Authorize(Roles = Reviewers)]
        public async Task<IActionResult> Approve(int publicationId)
        {
            var ok = await _publicationService.ReviewAsync(publicationId, User.Identity!.Name!, true, null);
            TempData["Message"] = ok ? "Book approved." : "That book was already reviewed.";
            return RedirectToAction(nameof(Review));
        }

        [HttpPost]
        [Authorize(Roles = Reviewers)]
        public async Task<IActionResult> Reject(int publicationId, string? reason)
        {
            if (string.IsNullOrWhiteSpace(reason) || reason.Length > 500)
                TempData["Message"] = "Enter a rejection reason of up to 500 characters.";
            else
                TempData["Message"] = await _publicationService.ReviewAsync(publicationId, User.Identity!.Name!, false, reason)
                    ? "Book rejected." : "That book was already reviewed.";
            return RedirectToAction(nameof(Review));
        }

        // the PDF is only for its author, reviewers and buyers whose payment is confirmed
        public async Task<IActionResult> Pdf(int id, [FromServices] ISalesService salesService)
        {
            var publication = await _publicationService.GetAsync(id);
            if (publication == null)
                return NotFound();

            var isAuthor = string.Equals(publication.AuthorUsername, User.Identity!.Name, StringComparison.OrdinalIgnoreCase);
            if (!isAuthor && !User.IsInRole("Librarian") && !User.IsInRole("Admin")
                && !await salesService.HasPaidAsync(User.Identity!.Name!, id))
                return Forbid();

            var path = _publicationService.GetPdfPath(publication);
            if (!System.IO.File.Exists(path))
                return NotFound();

            return PhysicalFile(path, "application/pdf");
        }
    }
}
